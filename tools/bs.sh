#!/bin/bash
# BlueStacks: tools/bs.sh install | start | snap <tên> | log | <lệnh adb shell...>
export MSYS_NO_PATHCONV=1; cd "$(dirname "$0")/.."; mkdir -p Shots
A="/c/Program Files/BlueStacks_nxt/HD-Adb.exe"; D="127.0.0.1:5555"; P=com.nicepeople.pickleball.center.point
case "$1" in
  install) "$A" connect $D >/dev/null; "$A" -s $D install -r Builds/Android/PickleBeach.apk;;
  start) "$A" -s $D logcat -c; "$A" -s $D shell am force-stop $P; "$A" -s $D shell monkey -p $P -c android.intent.category.LAUNCHER 1 | tail -1;;
  snap) "$A" -s $D exec-out screencap -p > "Shots/$2.png"; ls -la "Shots/$2.png";;
  log) "$A" -s $D logcat -d | grep -aE "Unity|AndroidRuntime|DEBUG  |libc  " | tail -${2:-60};;
  *) "$A" -s $D shell "$@";;
esac
