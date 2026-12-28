#!/bin/sh
# Turns the GitHub Pages copy into redirects when the website lives at another address.
# The address comes from the first line of the sitemap, so there is nothing else to set.
set -eu
cd "$(dirname "$0")/../website"
home=$(sed -n 's/.*<loc>\([^<]*\)<\/loc>.*/\1/p' sitemap.xml | head -n 1)
case $home in
  https://*.github.io/*) echo "The website lives here."; exit ;;
  https://*/) ;;
  *) echo "No website address in sitemap.xml" >&2; exit 1 ;;
esac
find . -name index.html | while read -r page; do
  path=${page#./}; url=$home${path%index.html}
  cat > "$page" <<HTML
<!doctype html>
<html lang="en">
<meta charset="utf-8">
<title>PartsProof has moved</title>
<link rel="canonical" href="$url">
<script>location.replace('$url' + location.hash)</script>
<meta http-equiv="refresh" content="0; url=$url">
<p>PartsProof has moved to <a href="$url">$url</a>.</p>
</html>
HTML
done
echo "Every page now leads to $home"
