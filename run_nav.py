import subprocess, json, sys

result = subprocess.run(
    ["mavis", "browser", "tool", "navigate", '{"url":"http://localhost:5050/articles"}'],
    capture_output=True, text=True, encoding="utf-8"
)
print("STDOUT:", result.stdout)
print("STDERR:", result.stderr)
print("RC:", result.returncode)
