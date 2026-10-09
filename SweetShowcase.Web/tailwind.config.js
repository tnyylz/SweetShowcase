/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    './Pages/**/*.cshtml',
    './Views/**/*.cshtml',
    './Areas/**/*.cshtml'
  ],
  theme: {
    extend: {
      colors: {
        cream: '#F7E5CD',
        blush: '#F4C6D0',
        rose: '#D98C9E',
        espresso: '#6B4A3F',
        gold: '#D4A857',
      },
      fontFamily: {
        heading: ['Fraunces', 'serif'],
        body: ['"Nunito Sans"', 'sans-serif'],
      }
    },
  },
  plugins: [],
}
