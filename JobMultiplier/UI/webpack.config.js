const path = require("path");
const MOD = require("./mod.json");

const OUTPUT_DIR = process.env.ST_OUT || path.join(__dirname, "dist");

module.exports = {
  mode: "production",
  entry: { [MOD.id]: "./src/index.tsx" },
  devtool: false,
  externalsType: "window",
  externals: {
    react: "React", "react-dom": "ReactDOM",
    "cs2/modding": "cs2/modding", "cs2/api": "cs2/api", "cs2/bindings": "cs2/bindings",
    "cs2/l10n": "cs2/l10n", "cs2/ui": "cs2/ui", "cs2/input": "cs2/input", "cs2/utils": "cs2/utils",
    "cohtml/cohtml": "cohtml/cohtml",
  },
  module: {
    rules: [{ test: /\.tsx?$/, use: "ts-loader", exclude: /node_modules/ }],
  },
  resolve: { extensions: [".tsx", ".ts", ".js"], modules: ["node_modules", path.join(__dirname, "src")] },
  output: { path: OUTPUT_DIR, library: { type: "module" }, publicPath: "coui://ui-mods/" },
  optimization: { minimize: false },
  experiments: { outputModule: true },
  plugins: [
    {
      apply(compiler) {
        compiler.hooks.compilation.tap("CSSPresence", (compilation) => {
          compilation.hooks.processAssets.tap({ name: "CSSPresence", stage: compilation.PROCESS_ASSETS_STAGE_ADDITIONS }, () => {
            for (const chunk of compilation.chunks) for (const file of chunk.files) {
              if (!file.endsWith(".mjs")) continue;
              const src = compilation.getAsset(file).source.source().toString();
              compilation.updateAsset(file, new compiler.webpack.sources.RawSource(
                src.replace("export {", "const hasCSS = false; export { hasCSS, ")));
            }
          });
        });
      },
    },
  ],
};
