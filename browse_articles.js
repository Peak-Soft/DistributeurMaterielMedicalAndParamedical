const { spawn } = require("child_process");
const fs = require("fs");
const path = require("path");

function mavis(args) {
  return new Promise((resolve, reject) => {
    const child = spawn("cmd", ["/c", "mavis", ...args], {
      shell: false,
      stdio: ["pipe", "pipe", "pipe"]
    });
    let stdout = "";
    let stderr = "";
    child.stdout.on("data", d => { stdout += d.toString("utf8"); });
    child.stderr.on("data", d => { stderr += d.toString("utf8"); });
    child.on("close", code => {
      if (code === 0) {
        try { resolve(JSON.parse(stdout.trim())); }
        catch(e) { resolve(stdout.trim()); }
      } else {
        reject(new Error(stderr || stdout));
      }
    });
    child.on("error", reject);
  });
}

(async () => {
  try {
    console.log("Opening tab...");
    const tab = await mavis(["browser", "tool", "open_tab", '{"url":"http://localhost:5050/articles","active":true}']);
    console.log("Opened tab:", JSON.stringify(tab));
    await new Promise(r => setTimeout(r, 3000));
    console.log("Navigating...");
    const nav = await mavis(["browser", "tool", "navigate", '{"tabId":' + tab.tabId + ',"url":"http://localhost:5050/articles"}']);
    console.log("Nav:", JSON.stringify(nav));
    await new Promise(r => setTimeout(r, 4000));
    console.log("Screenshot...");
    const ss = await mavis(["browser", "tool", "screenshot", '{"tabId":' + tab.tabId + ',"type":"png"}']);
    console.log("Screenshot result type:", typeof ss);
    if (ss && (ss.content || ss.data)) {
      const buf = Buffer.from((ss.content || ss.data), "base64");
      fs.writeFileSync("D:/DistributeurMaterielMedicalAndParamedical/screenshot.png", buf);
      console.log("Done!");
    } else {
      fs.writeFileSync("D:/DistributeurMaterielMedicalAndParamedical/screenshot_raw.json", JSON.stringify(ss, null, 2));
      console.log("Raw result saved.");
    }
  } catch(e) {
    console.error("ERROR:", e.message);
    process.exit(1);
  }
})();
