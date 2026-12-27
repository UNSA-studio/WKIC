"""Release-script tests. Mock GitHub CLI; never contact or publish to GitHub."""
from pathlib import Path
import hashlib
import json
import os
import subprocess
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[1]
SCRIPT = ROOT / 'packaging' / 'Publish-Release.sh'
MOCK = r'''#!/usr/bin/env python3
from pathlib import Path
import json, os, sys
a = sys.argv[1:]
base = Path(os.environ['MOCK_ROOT'])
with (base / 'calls.jsonl').open('a') as f: f.write(json.dumps(a) + chr(10))
mode = os.environ.get('MOCK_MODE', '')
state = base / 'release'
if a[:2] == ['release','view']:
    if '--json' in a:
        names = json.loads((base / 'assets.json').read_text())
        if mode == 'missing_remote_asset': names = names[:-1]
        print(chr(10).join(names))
        sys.exit(0)
    sys.exit(0 if state.exists() else 1)
if a[:2] == ['release','create']:
    state.write_text('draft')
    sys.exit(0)
if a[:2] == ['release','upload']:
    if mode == 'upload_fail': sys.exit(1)
    (base / 'assets.json').write_text(json.dumps([Path(p).name for p in a[2:] if Path(p).is_file()]))
    sys.exit(0)
if a[:2] == ['release','edit']:
    (base / 'published').write_text('yes')
    sys.exit(0)
sys.exit(9)
'''

class PublishReleaseTests(unittest.TestCase):
    def setUp(self):
        (ROOT / 'artifacts').mkdir(exist_ok=True)
        self.temp = tempfile.TemporaryDirectory(dir=ROOT / 'artifacts')
        self.addCleanup(self.temp.cleanup)
        self.work = Path(self.temp.name)
        package = self.work / 'package'
        package.mkdir()
        names = ('WinTP-Setup-x64.exe', 'WinTP-portable-x64.zip')
        for name in names: (package / name).write_bytes(b'test payload ' + name.encode())
        checks = [hashlib.sha256((package / n).read_bytes()).hexdigest() + '  ' + n for n in names]
        (package / 'SHA256.txt').write_text(chr(10).join(checks) + chr(10))
        evidence = self.work / 'verification' / 'nested results'
        evidence.mkdir(parents=True)
        for i in range(5): (evidence / ('screen ' + str(i) + '.png')).write_bytes(b'fixture')
        (evidence / 'PASS.json').write_text('{}')
        binaries = self.work / 'bin'
        binaries.mkdir()
        gh = binaries / 'gh'
        gh.write_text(MOCK)
        gh.chmod(0o755)
        self.env = dict(os.environ, PATH=str(binaries) + os.pathsep + os.environ['PATH'],
                        GH_TOKEN='mock-local-only', GITHUB_REPOSITORY='test/release-fixture',
                        GITHUB_SHA='a' * 40, MOCK_ROOT=str(self.work))

    def run_script(self):
        return subprocess.run(['bash', str(SCRIPT)], cwd=self.work, env=self.env,
                              capture_output=True, text=True, timeout=20)

    def calls(self):
        p = self.work / 'calls.jsonl'
        return [json.loads(s) for s in p.read_text().splitlines()] if p.exists() else []

    def test_shell_syntax(self):
        r = subprocess.run(['bash', '-n', str(SCRIPT)], capture_output=True, text=True)
        self.assertEqual(r.returncode, 0, r.stderr)

    def test_publish_nested_assets_with_spaces(self):
        r = self.run_script()
        self.assertEqual(r.returncode, 0, r.stderr)
        self.assertTrue((self.work / 'published').exists())
        assets = json.loads((self.work / 'assets.json').read_text())
        self.assertEqual(len(assets), 9)
        create = next(c for c in self.calls() if c[:2] == ['release', 'create'])
        self.assertIn('wintp-' + 'a' * 12, create)
        self.assertIn('a' * 40, create)
        self.assertIn('--draft', create)

    def test_reuse_existing_draft(self):
        (self.work / 'release').write_text('draft')
        self.assertEqual(self.run_script().returncode, 0)
        self.assertFalse(any(c[:2] == ['release','create'] for c in self.calls()))

    def test_checksum_failure_prevents_network_calls(self):
        (self.work / 'package' / 'WinTP-Setup-x64.exe').write_bytes(b'changed')
        self.assertNotEqual(self.run_script().returncode, 0)
        self.assertEqual(self.calls(), [])

    def test_missing_screenshot_prevents_draft(self):
        (self.work / 'verification' / 'nested results' / 'screen 4.png').unlink()
        self.assertNotEqual(self.run_script().returncode, 0)
        self.assertEqual(self.calls(), [])

    def test_upload_failure_does_not_publish(self):
        self.env['MOCK_MODE'] = 'upload_fail'
        self.assertNotEqual(self.run_script().returncode, 0)
        self.assertFalse((self.work / 'published').exists())

    def test_missing_remote_asset_does_not_publish(self):
        self.env['MOCK_MODE'] = 'missing_remote_asset'
        self.assertNotEqual(self.run_script().returncode, 0)
        self.assertFalse((self.work / 'published').exists())

if __name__ == '__main__':
    unittest.main(verbosity=2)