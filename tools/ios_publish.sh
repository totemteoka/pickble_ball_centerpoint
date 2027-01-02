#!/bin/bash
# Gói project Xcode trong Builds/iOS thành một commit ở nhánh ios-xcode (kho git riêng nằm ở Builds/ios-git). Chạy sau: tools/unity.sh ios
set -e; cd "$(dirname "$0")/.."; T=$PWD/tools/ios_files; N=$(git config user.name); M=$(git config user.email); URL=$(git remote get-url origin); V=$(git rev-parse --short HEAD); cd Builds/iOS
cp "$T/README.md" "$T/setup.sh" .; cp "$T/gitattributes" .gitattributes; cp "$T/gitignore" .gitignore; F=Frameworks/UnityRuntime.framework/UnityRuntime
gzip -6 -nc $F > UnityRuntime.gz; sha256sum $F | sed 's/ \*/  /' > UnityRuntime.sha256
export GIT_DIR=$PWD/../ios-git GIT_WORK_TREE=$PWD; rm -rf "$GIT_DIR"; git init -q -b ios-xcode; git config core.autocrlf false; git config core.longpaths true; git config user.name "$N"; git config user.email "$M"; git config http.postBuffer 524288000
git add -A; ! git ls-files --error-unmatch GoogleService-Info.plist >/dev/null 2>&1 || { echo "GoogleService-Info.plist sắp bị đưa lên kho công khai, dừng lại."; exit 1; }; git ls-files | grep -E '\.sh$|/IL2CPP/build/deploy_[^/]+/([^./]+|.*\.dylib)$' | tr '\n' '\0' | xargs -0 git update-index --chmod=+x
git commit -qm "Project Xcode xuất từ main $V

Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>"; git count-objects -vH | grep size; git push -f "$URL" HEAD:ios-xcode
