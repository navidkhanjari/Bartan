
/** @type {import('tailwindcss').Config} */
module.exports = {
    content: [
        '../../Areas/**/*.{cshtml,razor,html}',
        '../../Views/**/*.{razor,html,cshtml}',
        '../../Views/Shared/*.{razor,html,cshtml}',
        '../../Views/Shared/**/*.{razor,html,cshtml}',
        '../../Views/Shared/Components/**/*.{razor,html,cshtml}',
        './wwwroot/**/*.js',
        './wwwroot/Site/**/*.{html,js,css,razor}'],
    theme: {
        extend: {
            zIndex: {
                '70': '70',
                '100': '100',
                '110': '110',
            }
        }
    }
};
7