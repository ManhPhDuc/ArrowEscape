"""Generates one image through Yonsepo's OpenAI-style image API. The prompt is read from standard input.

Usage: YONSEPO_API_KEY=... python generate.py <out.png> <size> <transparent|opaque> [model] < prompt.txt
"""
import base64
import json
import os
import sys
import urllib.request

URL = "https://yonsepo.tech/v1/images/generations"


def generate(prompt, size, background, model="gpt-image-2.6"):
    body = {"model": model, "prompt": prompt, "size": size, "n": 1,
            "quality": "high", "background": background, "output_format": "png"}
    request = urllib.request.Request(URL, data=json.dumps(body).encode(), headers={
        "Authorization": "Bearer " + os.environ["YONSEPO_API_KEY"],
        "Content-Type": "application/json",
        "User-Agent": "image-client/1.0"})
    with urllib.request.urlopen(request, timeout=600) as response:
        return base64.b64decode(json.load(response)["data"][0]["b64_json"])


if __name__ == "__main__":
    image = generate(sys.stdin.read().strip(), *sys.argv[2:5])
    with open(sys.argv[1], "wb") as out:
        out.write(image)
