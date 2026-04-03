import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";

export default {
  content: ["./index.html", "./src/**/*.{ts,tsx}"],
  theme: {
    extend: {
      colors: {
        primary: {
          DEFAULT: "#2d6a4f",
          light: "#52b788",
          dark: "#1b4332",
        },
      },
    },
  },
  plugins: [react(), tailwindcss()],
  server: {
    port: 3002,
  },
};
