#!/usr/bin/env bash
# Only called by the release job after Windows verification succeeds.
set -u
set -o pipefail

fail() { printf '%s\n' "$*" >&2; exit 1; }
repo=${GITHUB_REPOSITORY:-}
sha=${GITHUB_SHA:-}
[[ -n $repo && $sha =~ ^[0-9a-f]{40}$ ]] || fail 'Missing repository or full source commit.'
[[ -n ${GH_TOKEN:-} ]] || fail 'GitHub release token is unavailable.'
command -v gh >/dev/null || fail 'GitHub CLI is unavailable.'

for name in WinTP-Setup-x64.exe WinTP-portable-x64.zip SHA256.txt; do
    [[ -s package/$name ]] || fail "Missing package/$name"
done
(cd package && sha256sum -c SHA256.txt) || fail 'Release checksum verification failed.'
assets=(package/WinTP-Setup-x64.exe package/WinTP-portable-x64.zip package/SHA256.txt)
images=0
evidence=0
# download-artifact preserves common-parent paths; do not assume a fixed depth.
while IFS= read -r -d '' file; do
    case $file in
        *.png) assets+=("$file"); images=$((images + 1)) ;;
        */PASS.json) assets+=("$file"); evidence=$((evidence + 1)) ;;
    esac
done < <(find verification -type f -print0)
(( images >= 5 && evidence == 1 )) || fail 'Missing UI screenshots or unique PASS.json evidence.'

tag="wintp-${sha:0:12}"
if ! gh release view "$tag" -R "$repo" >/dev/null 2>&1; then
    gh release create "$tag" -R "$repo" --draft --target "$sha" \
        --title 'Windows Test Program-WinTP 1.0.0' \
        --notes 'Windows x64. Self-contained, self-signed. Extract the entire portable ZIP. Screenshots use synthetic keyboard inputs and WARP software rendering, not hardware scores. Upstream notices and license texts are included in both packages.' \
        || fail 'Cannot create release draft.'
fi
gh release upload "$tag" -R "$repo" "${assets[@]}" --clobber || fail 'Release asset upload failed; draft remains unpublished.'
names=$(gh release view "$tag" -R "$repo" --json assets --jq '.assets[].name') || fail 'Cannot verify uploaded release assets.'
for file in "${assets[@]}"; do
    printf '%s\n' "$names" | grep -Fqx -- "${file##*/}" || fail "Uploaded asset missing: ${file##*/}"
done
gh release edit "$tag" -R "$repo" --draft=false --latest || fail 'Cannot publish verified release.'
printf 'Published %s (%s assets)\n' "$tag" "${#assets[@]}"
