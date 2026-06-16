const { spawn } = require("child_process");
const fs = require("fs");

function mavisCmd(args) {
  return new Promise((resolve, reject) => {
    const child = spawn("cmd", ["/c", "mavis", ...args], {
      shell: false, stdio: ["pipe", "pipe", "pipe"]
    });
    let out = "";
    child.stdout.on("data", d => { out += d.toString("utf8"); });
    child.stderr.on("data", d => { out += d.toString("utf8"); });
    child.on("close", code => {
      try { resolve(JSON.parse(out.trim())); }
      catch(e) { resolve(out.trim()); }
    });
    child.on("error", reject);
  });
}

(async () => {
  const r = await mavisCmd([
    "mcp", "call", "matrix", "matrix_describe_images",
    JSON.stringify({
      image_info: [{
        file: "C:/Users/FARES/.mavis/uploads/1781650776051-image.png",
        prompt: "Décris cette capture d'écran en détail. L'application est DentalManager, un logiciel de gestion de pharmacie parapharmacie. Qu'est-ce qui s'affiche ?"
      }]
    })
  ]);
  console.log(JSON.stringify(r.results ? r.results[0].description : r, null, 2));
})();
