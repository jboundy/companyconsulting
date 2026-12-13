// OAuth.Server.UI/vite.config.ts
import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  build: {
    outDir: "../../backend/oauth/OAuth.Server/wwwroot",
    emptyOutDir: true,
  },
  server: {
    port: 5174,
    proxy: {
      // During dev, proxy /login and /connect to OAuth.Server so everything is still same-origin
      "/login": {
        target: "http://localhost:5105",
        changeOrigin: true,
        bypass(req) {
          // Let Vite serve the React page on browser GET /login; forward POST /login to FastEndpoints
          if (req.method === "GET") return req.url;
        },
      },
      "/connect": {
        target: "http://localhost:5105",
        changeOrigin: true,
      },
    },
  },
});