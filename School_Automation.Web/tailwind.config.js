/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        brand: {
          purple: '#3C3489',
          lavender: '#F0EFF8',
          border: '#E0DEEB',
          lilac: '#EEEDFE',
          subtitle: '#AFA9EC',
          lightBtn: '#F7F6FF',
          hoverBtn: '#D6D3F5'
        }
      },
      fontFamily: {
        sans: ['Inter', 'system-ui', 'sans-serif'],
      }
    },
  },
  plugins: [],
}
