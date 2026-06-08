import urllib.request
import json

url = "http://localhost:5159/api/auth/login"
data = {"Username": "admin", "Password": "password123"}
data = json.dumps(data).encode("utf-8")

req = urllib.request.Request(url, data=data, headers={"Content-Type": "application/json"})

try:
    with urllib.request.urlopen(req) as response:
        print("Status:", response.status)
        print("Response:", response.read().decode("utf-8"))
except urllib.error.HTTPError as e:
    print("Error:", e.code, e.reason)
    print("Response:", e.read().decode("utf-8"))
except Exception as e:
    print("Failed:", e)
