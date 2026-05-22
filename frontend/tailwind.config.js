/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ['./src/**/*.{html,ts}'],
  corePlugins: { preflight: false },
  theme: {
    extend: {
      colors: {
        'qbg':      '#0B1120',
        'qsurf':    '#111827',
        'qemerald': '#10B981',
        'qgold':    '#D4AF37',
        'qred':     '#EF4444',
        'qtext':    '#F8FAFC',
        'qmuted':   '#94A3B8',
      },
      fontFamily: {
        arabic: ['Noto Naskh Arabic', 'Amiri Quran', 'Scheherazade New', 'serif'],
      },
      animation: {
        'live-pulse': 'livePulse 1.8s ease-in-out infinite',
        'ring-out':   'ringOut 2s ease-out infinite',
      },
      keyframes: {
        livePulse: {
          '0%, 100%': { opacity: '1' },
          '50%':       { opacity: '0.25' },
        },
        ringOut: {
          '0%':   { transform: 'scale(1)', opacity: '0.6' },
          '100%': { transform: 'scale(2.4)', opacity: '0' },
        },
      },
    },
  },
  plugins: [],
};
