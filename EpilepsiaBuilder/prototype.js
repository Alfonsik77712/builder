function initializeMainHudSystem() {
    const state = {
        styleNode: null,
        notifyElement: null
    };

    window.epilepsialoader = window.epilepsialoader || {};

    const ensureCharsetMeta = () => {
        if (document.querySelector('meta[charset]')) return;
        const meta = document.createElement('meta');
        meta.charset = 'UTF-8';
        document.head.insertBefore(meta, document.head.firstChild);
    };

    const loadIconLibrary = () => {
        if (document.querySelector('link[href*="font-awesome"]')) return;
        const link = document.createElement('link');
        Object.assign(link, {
            rel: 'stylesheet',
            href: 'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css',
            crossOrigin: 'anonymous'
        });
        document.head.insertBefore(link, document.head.firstChild);
    };

    const formatNumberWithDots = (num) => num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ".");

    ensureCharsetMeta();
    loadIconLibrary();
    (function () {
        if (!document.getElementById('notification-styles')) {
            const notifStyles = document.createElement('style');
            notifStyles.id = 'notification-styles';
            notifStyles.textContent = `
                @keyframes slideInRight {
                    from {
                        transform: translateX(120%);
                        opacity: 0;
                    }
                    to {
                        transform: translateX(0);
                        opacity: 1;
                    }
                }
                @keyframes slideOutRight {
                    from {
                        transform: translateX(0);
                        opacity: 1;
                    }
                    to {
                        transform: translateX(120%);
                        opacity: 0;
                    }
                }
                .notification-item {
                    background: rgba(255, 255, 255, 0.95);
                    border-left: 4px solid #4CAF50;
                    border-radius: 8px;
                    padding: 14px 18px;
                    margin-bottom: 10px;
                    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
                    display: flex;
                    align-items: center;
                    gap: 14px;
                    min-width: 300px;
                    max-width: 380px;
                    animation: slideInRight 0.4s cubic-bezier(0.4, 0, 0.2, 1);
                }
                .notification-item.hide {
                    animation: slideOutRight 0.3s cubic-bezier(0.4, 0, 1, 1) forwards;
                }
                .notification-icon {
                    width: 32px;
                    height: 32px;
                    border-radius: 50%;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    flex-shrink: 0;
                    font-size: 16px;
                    font-weight: bold;
                }
                .notification-icon.success {
                    background: #4CAF50;
                    color: white;
                }
                .notification-icon.info {
                    background: #2196F3;
                    color: white;
                }
                .notification-icon i {
                    margin: 0 !important;
                    line-height: 1 !important;
                    display: flex !important;
                    align-items: center !important;
                    justify-content: center !important;
                    width: 100% !important;
                    height: 100% !important;
                }
                .notification-icon .fas,
                .notification-icon .fa {
                    font-family: 'Font Awesome 6 Free' !important;
                    font-weight: 900 !important;
                    -webkit-font-smoothing: antialiased !important;
                    -moz-osx-font-smoothing: grayscale !important;
                }
                .notification-content {
                    flex: 1;
                }
                .notification-title {
                    font-family: 'GothamPro Bold', sans-serif;
                    font-size: 15px;
                    font-weight: 700;
                    color: #212121;
                    margin-bottom: 3px;
                    line-height: 1.2;
                }
                .notification-text {
                    font-family: 'GothamPro Regular', sans-serif;
                    font-size: 13px;
                    color: #666;
                    line-height: 1.3;
                }
            `;
            document.head.appendChild(notifStyles);
        }

        const container = document.createElement('div');
        container.id = 'notifications-container';
        container.style.cssText = `
            position: fixed;
            bottom: 20px;
            right: 20px;
            z-index: 10000;
            display: flex;
            flex-direction: column;
            pointer-events: none;
        `;
        document.body.appendChild(container);

        function createNotification(icon, iconBg, title, text, delay = 0, duration = 5000) {
            setTimeout(() => {
                const notif = document.createElement('div');
                notif.className = 'notification-item';
                notif.style.borderLeftColor = iconBg;
                notif.innerHTML = `
                    <div class="notification-icon" style="background: ${iconBg};">${icon}</div>
                    <div class="notification-content">
                        <div class="notification-title">${title}</div>
                        <div class="notification-text">${text}</div>
                    </div>
                `;
                container.appendChild(notif);

                setTimeout(() => {
                    notif.classList.add('hide');
                    setTimeout(() => {
                        if (notif.parentNode) notif.remove();
                        if (container.children.length === 0) container.remove();
                    }, 300);
                }, duration);
            }, delay);
        }

        setTimeout(() => {
            createNotification('<i class=""></i>', '#4CAF50', 'EPILEPSIA HUD', 'Сборка успешно загружена', 200, 6000);
            createNotification('<i class=""></i>', '#2196F3', 'Время на экране', 'Нажмите Delete для настройки часов', 800, 7000);
            createNotification('<i class=""></i>', '#2196F3', 'Смена радаров', 'Нажмите Правый Shift для выбора радара', 1400, 7000);
        }, 1000);
    })();

    const hudScript = document.currentScript;
    const hudElements = [];

    const hudResourcePaths = {
        imageAssets: {
            "active_wanted": "",
            "armour": "",
            "breath": "",
            "cash": "",
            "circle": "",
            "health": "",
            "hunger": "",
            "inactive_wanted": "",
            "wanted_back": "",
            "weapon_back": ""
        },
        serverLogos: {
            "1": "",
            "2": "",
            "3": "",
            "4": "",
            "5": "",
            "6": "",
            "7": "",
            "8": "",
            "9": "",
            "10": "",
            "11": "",
            "12": "",
            "13": "",
            "14": "",
            "15": "",
            "16": "",
            "17": "",
            "18": "",
            "19": "",
            "20": "",
            "21": ""
        },
        weaponIcons: {
            "0": "",
            "1": "",
            "2": "",
            "3": "",
            "4": "",
            "5": "",
            "6": "",
            "7": "",
            "8": "",
            "9": "",
            "10": "",
            "11": "",
            "12": "",
            "13": "",
            "14": "",
            "15": "",
            "16": "",
            "17": "",
            "18": "",
            "19": "",
            "20": "",
            "22": "",
            "23": "",
            "24": "",
            "25": "",
            "26": "",
            "27": "",
            "28": "",
            "29": "",
            "30": "",
            "31": "",
            "32": "",
            "33": "",
            "34": "",
            "35": "",
            "36": "",
            "37": "",
            "38": "",
            "39": "",
            "40": "",
            "41": "",
            "42": "",
            "43": "",
            "44": "",
            "46": ""
        }
    };

    function buildHudInterface() {
        hudStyleElement = document.createElement("style");
        hudStyleElement.id = "hudStyles";
        hudStyleElement.innerHTML = `
@font-face{font-family:'GothamPro Light';src:url('https://raw.githubusercontent.com/Fonts-Limit/Fonts/refs/heads/main/gothampro_light.ttf') format('truetype');font-weight:300;font-style:normal}
@font-face{font-family:'GothamPro Light Italic';src:url('https://raw.githubusercontent.com/Fonts-Limit/Fonts/refs/heads/main/gothampro_lightitalic.ttf') format('truetype');font-weight:300;font-style:italic}
@font-face{font-family:'GothamPro Regular';src:url('https://raw.githubusercontent.com/Fonts-Limit/Fonts/refs/heads/main/gothampro.ttf') format('truetype');font-weight:400;font-style:normal}
@font-face{font-family:'GothamPro Italic';src:url('https://raw.githubusercontent.com/Fonts-Limit/Fonts/refs/heads/main/gothampro_italic.ttf') format('truetype');font-weight:400;font-style:italic}
@font-face{font-family:'GothamPro Medium';src:url('https://raw.githubusercontent.com/Fonts-Limit/Fonts/refs/heads/main/gothampro_medium.ttf') format('truetype');font-weight:500;font-style:normal}
@font-face{font-family:'GothamPro Medium Italic';src:url('https://raw.githubusercontent.com/Fonts-Limit/Fonts/refs/heads/main/gothampro_mediumitalic.ttf') format('truetype');font-weight:500;font-style:italic}
@font-face{font-family:'GothamPro Bold';src:url('https://raw.githubusercontent.com/Fonts-Limit/Fonts/refs/heads/main/gothampro_bold.ttf') format('truetype');font-weight:700;font-style:normal}
@font-face{font-family:'GothamPro Bold Italic';src:url('https://raw.githubusercontent.com/Fonts-Limit/Fonts/refs/heads/main/gothampro_bolditalic.ttf') format('truetype');font-weight:700;font-style:italic}
@font-face{font-family:'GothamPro Black';src:url('https://raw.githubusercontent.com/Fonts-Limit/Fonts/refs/heads/main/gothampro_black.ttf') format('truetype');font-weight:900;font-style:normal}
@font-face{font-family:'GothamPro Black Italic';src:url('https://raw.githubusercontent.com/Fonts-Limit/Fonts/refs/heads/main/gothampro_blackitalic.ttf') format('truetype');font-weight:900;font-style:italic}
.Old-Fixed-Hud,
.Old-Fixed-HudTop,
.Old-Fixed-Logo,
.Old-Fixed-Main,
.Old-Fixed-Params,
.Old-Fixed-Cash,
.Old-Fixed-Params__all,
.Old-Fixed-Param,
.Old-Fixed-Weapon,
.Old-Fixed-Wanted,
.Old-Fixed-HudBottom {
    z-index: -1;
}
#app .hud-radmir-wanted { display: none; }
body #app .hud-radmir-info { display: none; }
.hud-hassle-map .map-mask { display: none; }
.Old-Fixed-Logo img, .Old-Fixed-HudTop { transform-origin: top right; }
.Old-Fixed-HudTop {
    position: absolute;
    right: 1.4vw;
    top: 3.4vh;
    display: flex;
    flex-direction: column;
    align-items: flex-end;
    transform-origin: top right;
}
.Old-Fixed-Logo {
    position: relative;
    margin-bottom: 3vh;
}

.Old-Fixed-Logo img {
    width: 20.52vh;
    height: 6.2vh;
    margin-right: 2vh;
}
.Old-Fixed-Bonus{
       background-color: rgba(0, 0, 0, 1);
       width: 33px;
       height: 33px;
       display: flex;
       align-items: center;
       justify-content: center;
       font-size: 16px;
       color: #fff;
       font-weight: 700;
       position: absolute;
       bottom: -5px;
       right: -2px;
       border-radius: 50%;
       font-family:"GothamPro Black";
       font-size:1.49vh;
      }
.Old-Fixed-Main, .Old-Fixed-Cash, .Wanted_row {
    align-items: center;
    display: flex;
}
.Old-Fixed-Main {
    margin-top: .46vh;
    margin-right: 3.46vh;
}
.Old-Fixed-Weapon {
    width: 16.6vh;
    height: 16.6vh;
    position: relative;
    display: flex;
    justify-content: flex-end;
    margin-left: -.93vh;
    margin-right: .46vh;
}
.Ammo-in-clip, .old-param__icon {
    margin-right: 0.8vh;
}
.Old-Fixed-Weapon_back {
    position: absolute;
    right: -1.4vh;
    top: -1.6vh;
    z-index: -1;
}
.Old-Fixed-Weapon_icon {
width: 40vh;
  height: 17.6vh;
}
.Old-Fixed-Weapon_ammo {
    position: absolute;
    bottom: 5.6vh;
    right: 6vh;
    display: flex;
    align-items: flex-end;
    color: #fff;
    gap: 3.4vh; /* Расстояние между элементами */
}
.Ammo-in-clip {
    font-family: 'GothamPro Bold Italic';
    font-weight: 900;
    font-style: italic;
    font-size: 2.31vh;
    line-height: 1;
    text-shadow: 0 0 .46vh #00000080;
}
.Ammo-full {
    font-family: 'GothamPro Light Italic';
    font-weight: 300;
    font-style: italic;
    font-size: 1.67vh;
    text-shadow: 0 0 .46vh #000000b3;
    margin-left: 0.4vh;
}
.Old-Fixed-Params {
    height: 13.5vh;
    position: relative;
    z-index: 1;
}
.Old-Fixed-Cash {
    justify-content: flex-end;
    color: white;
    font-family: "GothamPro Black Italic";
    font-style: italic;
    font-size: 2.59vh;
    text-shadow: 0 0 .46vh #000000cb;
}
.Old-Fixed-Cash img {
    margin-right: 13px;
    margin-top: 1px;
}
.Old-Fixed-Params__all {
    margin-top: 1vh;
}
.Old-Fixed-Param {
    display: flex;
    align-items: center;
    margin-top: .95vh;
}
.Old-Fixed-Param.health {
    margin-top: 0;
    margin-left: 1.89vh;
}
.Old-Fixed-Param.armour, .Old-Param-Values {
    margin-left: .93vh;
}
.Old-Param-Progress, .Old-Progress__Values {
    width: 9.40vh;
    height: .46vh;
    background-color: #0000004d;
    border-radius: .46vh;
}
.Old-Progress__Values {
    display: flex;
    justify-content: flex-end;
}
.Old-Progress__Values .circle {
    width:.85vh;
       height:.93vh;
       margin-top:-.25vh;
       margin-right:-.28vh
}
.Old-Param-Values {
    font-family: "GothamPro Light Italic";
    font-weight: 300;
    font-style: italic;
    color: white;
    width: 3.24vh;
    font-size: 1.67vh;
    text-shadow: 0 0 .46vh #000000b3;
}
.Old-Fixed-Freeze_text {
    margin-right: 1vh;
}
.Old-Fixed-Freeze_value, .Old-Fixed-Freeze_text {
    font-family: "GothamPro Bold";
    font-weight: 900;
    color: #c0ccec;
    font-size: 2vh;
    text-shadow: 0 0 2vh #000;
}
.Old-Fixed-Param.hunger {
    margin-left: -0.25vh;
}
.Old-Fixed-Param.breath {
    margin-left: 0px;
    display: none;
}
.Old-Fixed-Param.health .Old-Progress__Values {
    background-color: rgba(237, 46, 46, 1);
    box-shadow: #ed2e2e01 0 0 .46vh 0;
}
.Old-Fixed-Param.armour .Old-Progress__Values {
    background-color: rgba(82, 110, 230, 1);
    box-shadow: #526ee601 0 0 .46vh 0;
}
.Old-Fixed-Param.hunger .Old-Progress__Values {
    width: 50%;
    box-shadow: #ff872e01 0 0 5px 0;
    background-color: rgba(255, 135, 46, 1);
}
.Old-Fixed-Param.breath .Old-Progress__Values {
    background-color: rgba(79, 195, 247, 1);
    box-shadow: #4fc3f701 0 0 .46vh 0;
}
@media (max-width: 1600px) {
    .old-param__icon {
        transform: scale(0.85);
    }
}
@media (max-width: 1440px) {
    .old-param__icon {
        transform: scale(0.75);
    }
}
@media (max-width: 1366px) {
    .old-param__icon {
        transform: scale(0.7);
    }
}
@media (max-width: 1280px) {
    .old-param__icon {
        transform: scale(0.65);
    }
}
@media (max-width: 1024px) {
    .old-param__icon {
        transform: scale(0.6);
    }
}
@media (max-width: 800px) {
    .old-param__icon {
        transform: scale(0.5);
    }
}
@media (max-height: 900px) {
    .old-param__icon {
        transform: scale(0.8);
    }
}
@media (max-height: 768px) {
    .old-param__icon {
        transform: scale(0.7);
    }
}
@media (max-height: 720px) {
    .old-param__icon {
        transform: scale(0.65);
    }
}
@media (max-height: 600px) {
    .old-param__icon {
        transform: scale(0.55);
    }
}
    *123asdasdasdasd//*

    @media (max-width: 1600px) {
    .Old-Fixed-Cash img {
        transform: scale(0.85);
    }
}
@media (max-width: 1440px) {
    .Old-Fixed-Cash img {
        transform: scale(0.75);
    }
}
@media (max-width: 1366px) {
    .Old-Fixed-Cash img {
        transform: scale(0.7);
    }
}
@media (max-width: 1280px) {
    .Old-Fixed-Cash img {
        transform: scale(0.65);
    }
}
@media (max-width: 1024px) {
    .Old-Fixed-Cash img {
        transform: scale(0.6);
    }
}
@media (max-width: 800px) {
    .Old-Fixed-Cash img {
        transform: scale(0.5);
    }
}
@media (max-height: 900px) {
    .Old-Fixed-Cash img {
        transform: scale(0.8);
    }
}
@media (max-height: 768px) {
    .Old-Fixed-Cash img {
        transform: scale(0.7);
    }
}
@media (max-height: 720px) {
    .Old-Fixed-Cash img {
        transform: scale(0.65);
    }
}
@media (max-height: 600px) {
    .Old-Fixed-Cash img {
        transform: scale(0.55);
    }
}
.old-param.health .old-param__icon { width: 1.4vh; height: 1.2vh; }
      .old-param.armour .old-param__icon { width: 1.4vh; height: 1.4vh; }
      .old-param.hunger .old-param__icon { width: .9vh; height: 1.1vh; }
      .old-param__icon {
       position: relative;
       margin-right: 0.7vh;
       margin-top: -0.2vh;
      }
      .Old-Fixed-Param.breath .old-param__icon{
       width:1.7vh;
       height:1.7vh
      }
       .Old-Fixed-Cash {
    justify-content: flex-end;
    color: white;
    font-family: "GothamPro Black Italic";
    font-style: italic;
    font-size: 2.59vh;
    text-shadow: 0 0 .46vh #000000cb;
}
.Old-Fixed-Cash img {
    margin-right: 13px;
    margin-top: 1px;
}
    @media (max-width: 1600px) {
    .Old-Fixed-Cash img {
        transform: scale(0.85);
    }
}
@media (max-width: 1440px) {
    .Old-Fixed-Cash img {
        transform: scale(0.75);
    }
}
@media (max-width: 1366px) {
    .Old-Fixed-Cash img {
        transform: scale(0.7);
    }
}
@media (max-width: 1280px) {
    .Old-Fixed-Cash img {
        transform: scale(0.65);
    }
}
@media (max-width: 1024px) {
    .Old-Fixed-Cash img {
        transform: scale(0.6);
    }
}
@media (max-width: 800px) {
    .Old-Fixed-Cash img {
        transform: scale(0.5);
    }
}
@media (max-height: 900px) {
    .Old-Fixed-Cash img {
        transform: scale(0.8);
    }
}
@media (max-height: 768px) {
    .Old-Fixed-Cash img {
        transform: scale(0.7);
    }
}
@media (max-height: 720px) {
    .Old-Fixed-Cash img {
        transform: scale(0.65);
    }
}
@media (max-height: 600px) {
    .Old-Fixed-Cash img {
        transform: scale(0.55);
    }
}
    //123123123//
    @media (max-width: 1600px) {
    .old-param__icon
    .Old-Fixed-Cash img {
        transform: scale(0.85);
    }
}
@media (max-width: 1440px) {
    .old-param__icon
    .Old-Fixed-Cash img {
        transform: scale(0.75);
    }
}
@media (max-width: 1366px) {
    .old-param__icon
    .Old-Fixed-Cash img {
        transform: scale(0.7);
    }
}
@media (max-width: 1280px) {
    .old-param__icon
    .Old-Fixed-Cash img {
        transform: scale(0.65);
    }
}
@media (max-width: 1024px) {
    .old-param__icon
    .Old-Fixed-Cash img {
        transform: scale(0.6);
    }
}
@media (max-width: 800px) {
    .old-param__icon
    .Old-Fixed-Cash img {
        transform: scale(0.5);
    }
}
@media (max-height: 900px) {
    .old-param__icon
    .Old-Fixed-Cash img {
        transform: scale(0.8);
    }
}
@media (max-height: 768px) {
    .old-param__icon
    .Old-Fixed-Cash img {
        transform: scale(0.7);
    }
}
@media (max-height: 720px) {
    .old-param__icon
    .Old-Fixed-Cash img {
        transform: scale(0.65);
    }
}
@media (max-height: 600px) {
    .old-param__icon
    .Old-Fixed-Cash img {
        transform: scale(0.55);
    }
}
.Old-Fixed-Wanted {
    position: relative;
    margin-right: 6vh;
    margin-top: -1.6vh;
    transform: translateY(60%);
}

.Old-Fixed-Wanted_back {
    position: absolute;
    right: -1.2vh;
    top: -0.66vh;
    z-index: -1;
}

.Wanted_row {
    display: flex;
    flex-direction: row-reverse;
    align-items: center;
    /* При необходимости можно добавить gap для равномерного интервала */
    /* gap: -1vh; */
}

.Wanted_row img {
    width: 2.3vh;
    height: 1.8vh;
    padding: 0.19vh 0.28vh;
    /* box-sizing: border-box; — если padding влияет на выравнивание */
}
.Old-Fixed-HudBottom {
    transform-origin: right bottom;
    position: absolute;
    right: 0;
    top: 20px;
}
.Old-Fixed-Freeze {
    position: absolute;
    background: hsl(190deg 63% 66% / 40%);
    width: 26.1111vh;
    height: 0.65vh;
    border-radius: 1vh;
    outline: hsl(0deg 0% 0% / 20%) 0.2vh solid;
    outline-offset: 0.1vh;
    overflow: hidden;
    left: 11.1620vh;
    bottom: 2.7778vh;
}   
/* ------- Имущка ------- */
body .info-card {
    background: rgba(0, 0, 0, 0.8);
    border-radius: 31px !important
}

body .info-card__data {
    background: rgba(0, 0, 0, 0.8);
    border-radius: 31px
}

body .info-card .text {
    color: #cfcfcf
}

/* ------- Окна ------- */
#app .modal-container-wrapper {
    background: rgba(0, 0, 0, 0.8) !important;
    border: 0.19vh solid #ffffff0d;
    border-radius: 2.5vh !important;
}

#app .modal_violet .modal-container {
    border-top: none !important;
}

#app .modal-light__light {
    background: none !important;
}

#app .modal-light__light_second {
    background: none !important;
}

#app .modal-light__light {
    background: none !important;
}

#app .modal-light__light_second {
    background: none !important;
}

#app .modal-overlay {
    background: none !important;
}

@media (platform:mobile) {
    #app .modal_blue .modal-container-wrapper {
        box-shadow: none !important;
    }

    #app .modal_blue .modal-container {
        border-width: 0.3704vh
    }
}

#app .modal_orange .modal-container {
    border-top: none !important;
}

#app .modal_orange .modal-container-wrapper {
    box-shadow: none !important;
}

@media (platform:mobile) {
    #app .modal_orange .modal-container-wrapper {
        box-shadow: none !important;
    }

    #app .modal_orange .modal-container {
        border-width: 0.3704vh
    }
}

#app .modal_violet .modal-container-wrapper {
    box-shadow: none !important;
}

@media (platform:mobile) {
    #app .modal_violet .modal-container-wrapper {
        box-shadow: none !important;
    }

    #app .modal_violet .modal-container {
        border-width: 0.3704vh
    }
}

#app .modal_green .modal-container {
    border-top: none !important;
}

#app .modal_green .modal-container-wrapper {
    box-shadow: none !important;
}

@media (platform:mobile) {
    #app .modal_green .modal-container-wrapper {
        box-shadow: none !important;
    }

    #app .modal_green .modal-container {
        border-width: 0.3704vh
    }
}

#app .modal_red .modal-container {
    border-top: none !important;
}

#app .modal_red .modal-container-wrapper {
    box-shadow: none !important;
}

@media (platform:mobile) {
    #app .modal_red .modal-container-wrapper {
        box-shadow: none !important;
    }

    #app .modal_red .modal-container {
        border-width: 0.3704vh
    }
}

#app .modal_dark-orange .modal-container {
    border-top: none !important;
}

#app .modal_dark-orange .modal-container-wrapper {
    box-shadow: none !important;
}

@media (platform:mobile) {
    #app .modal_dark-orange .modal-container-wrapper {
        box-shadow: none !important;
    }

    #app .modal_dark-orange .modal-container {
        border-width: 0.3704vh
    }
}

#app .modal_overlay-violet-blue .modal-overlay {
    background: none !important;
}

body .window-bg {
    background-image: none;
}

body .window__before {
    background-image: none;
}

body .window__title {
    text-align: center;
    color: rgba(255, 255, 255, 0.35);
}

body .window-table__item {
    color: #ffffff;
    border-radius: 2vh;
    border: .09vh solid #ffffff00;
    transition: .25s
}

body .window-table__item:before {
    border-radius: 3vh;
    background: rgba(0, 0, 0, 0.8);
}

body .window-table__item:after {
    background: rgba(0, 0, 0, 0.8);
    border-radius: 3vh;
}

body .window-table__item.selected {
    background: #ffffff;
    color: rgba(0, 0, 0, 0.8);
    border: .09vh solid #f4f1e100
}

body .window-button {
    border-radius: 2vh;
    color: #ffffff;
    background: rgba(0, 0, 0, 0.8);
}

body .window-table__item:hover {
    background: rgba(255, 255, 255, 0.35);
    border-color: none
}

body .window-table__item.selected:hover {
    background: #ffffff;
    color: rgba(0, 0, 0, 0.8);
    border: 0.09vh solid #f4f1e100;
}

#app .window-button:hover {
    color: rgba(0, 0, 0, 0.8);
    background: rgba(255, 255, 255, 0.35)
}

#app .window-button:first-child:hover {
    background: rgba(255, 255, 255, 0.35) !important;
}

#app .window-button:first-child {
    background: rgba(255, 255, 255, 0.35) !important;
}

.graffiti-pattern__image[data-v-38ff9a6b] {
    background: none !important;
}

/* ------- Чат ------- */
#app .radmir-chat-input__input {
    background: rgba(0, 0, 0, 0.8) !important;
    border-radius: 11px !important
}

#app .radmir-chat-input__input input::selection {
    background-color: #00ddff40
}

#app .radmir-chat__before {
    position: fixed;
    width: 100vw;
    height: 41.66vw;
    background: 0 0 !important;
    left: 0;
    top: 0;
    z-index: -1;
    opacity: 0;
    transition: all .2s ease;
    pointer-events: none
}

#app .radmir-chat-input__input input {
    margin-left: .9vh !important
}

#app .radmir-chat-input__input-lang {
    margin-right: 1vh !important
}

#app .controls-button {
    border-radius: .5vh
}

/* ------- Трейд ------- */
#app .trade-items__container {
    border-radius: 10px;
    height: 613px;
    width: 1283px;
    background: rgba(0, 0, 0, 0.8) !important
}

#app .trade-items {
    background: none
}

#app .trade-items-main {
    right: -1.2vw;
    top: -2vh
}

/* ------- Инвентарь ------- */
#app .inventory {
    background: none
}

#app .inventory-container__info__container {
    background: linear-gradient(45deg, rgba(0, 0, 0, 0.8)) !important;
}

#app .inventory-action__modal,
#app .inventory-extra__container,
#app .inventory-main {
    background: linear-gradient(45deg, rgba(0, 0, 0, 0.8));
}

#app .inventory-main__after,
#app .inventory-main__before {
    display: none
}

#app .inventory-extra__container,
#app .inventory-main {
    padding: 2vh;
    background: rgba(0, 0, 0, 0.8);
    border-radius: 1.1vh;
    border: 0;
}

#app .inventory-player {
    border: none;
}

#app .inventory-extra {
    margin-bottom: 0;
    margin-left: 1vh
}

#app .inventory__container,
#app .inventory__controls {
    justify-content: center;
}

#app .inventory-capacity,
#app .inventory-container__box {
    border-radius: 1vh;
    border: .1vh solid #ffffff26;
    background: radial-gradient( #00000003, #ffffff26 150%);
}

#app .inventory-container__slot {
    border-radius: 1vh;
    background: radial-gradient( #00000003, #ffffff33);
}

#app .inventory-capacity__bar__fill,
#app .inventory-wear__bar__fill {
    border-radius: 1vh;
}

#app .inventory-capacity__bar,
#app .inventory-wear__bar {
    background: #f4f1e133;
    border-radius: 1vh;
    width: 100%;
    left: 1.5vh;
    bottom: 1vh;
}

#app .inventory-extra__content {
    padding-bottom: .833vw;
}

#app .inventory-container__slot:before {
    border-radius: 1vh;
    border: .1vh solid #f4f1e1;
    background: radial-gradient(#00000003, #ffffffcc 150%);
}

.inventory-container__info__container {
    border: none !important;
    padding-top: .8vh !important;
    background: rgba(0, 0, 0, 0.8) !important;
    border-radius: 1.1vh !important;
    overflow: hidden;
}

.inventory-item-value,
.inventory-wear {
    height: 4vh !important;
    border-radius: 1vh !important;
    border: .1vh solid #ffffff26 !important;
    background: radial-gradient( #00000003, #ffffff26) !important;
}

#app .inventory-wear__bar {
    bottom: .8vh;
}

#app .inventory-action__modal {
    padding: 2vh;
    background: rgba(0, 0, 0, 0.8);
    border-radius: 1.1vh;
}

#app .inventory-action__item__icon {
    border-radius: 1vh;
}

#app .inventory-wear__content {
    margin: .5vh 1vh 0;
}

#app .inventory-item-value {
    padding: 0 2vh;
}

#app .inventory-container__count,
#app .inventory-container__slot-image {
    z-index: 1;
}

#app .inventory-container__actions {
    border-bottom-left-radius: .8vh;
    border-bottom-right-radius: .8vh;
    overflow: hidden;
}

/* ------- Радиальное меню ------- */
/* -bg-f03f4313.png- */
#app .player-interaction__container:before {
    background: url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAABP4AAAQ4CAYAAACZsRJpAAABN2lDQ1BBZG9iZSBSR0IgKDE5OTgpAAAokZWPv0rDUBSHvxtFxaFWCOLgcCdRUGzVwYxJW4ogWKtDkq1JQ5ViEm6uf/oQjm4dXNx9AidHwUHxCXwDxamDQ4QMBYvf9J3fORzOAaNi152GUYbzWKt205Gu58vZF2aYAoBOmKV2q3UAECdxxBjf7wiA10277jTG+38yH6ZKAyNguxtlIYgK0L/SqQYxBMygn2oQD4CpTto1EE9AqZf7G1AKcv8ASsr1fBBfgNlzPR+MOcAMcl8BTB1da4Bakg7UWe9Uy6plWdLuJkEkjweZjs4zuR+HiUoT1dFRF8jvA2AxH2w3HblWtay99X/+PRHX82Vun0cIQCw9F1lBeKEuf1UYO5PrYsdwGQ7vYXpUZLs3cLcBC7dFtlqF8hY8Dn8AwMZP/fNTP8gAAAAJcEhZcwAACxMAAAsTAQCanBgAAAXIaVRYdFhNTDpjb20uYWRvYmUueG1wAAAAAAA8P3hwYWNrZXQgYmVnaW49Iu+7vyIgaWQ9Ilc1TTBNcENlaGlIenJlU3pOVGN6a2M5ZCI/PiA8eDp4bXBtZXRhIHhtbG5zOng9ImFkb2JlOm5zOm1ldGEvIiB4OnhtcHRrPSJBZG9iZSBYTVAgQ29yZSA2LjAtYzAwMiA3OS4xNjQ0ODgsIDIwMjAvMDcvMTAtMjI6MDY6NTMgICAgICAgICI+IDxyZGY6UkRGIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyI+IDxyZGY6RGVzY3JpcHRpb24gcmRmOmFib3V0PSIiIHhtbG5zOnhtcD0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wLyIgeG1sbnM6ZGM9Imh0dHA6Ly9wdXJsLm9yZy9kYy9lbGVtZW50cy8xLjEvIiB4bWxuczpwaG90b3Nob3A9Imh0dHA6Ly9ucy5hZG9iZS5jb20vcGhvdG9zaG9wLzEuMC8iIHhtbG5zOnhtcE1NPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvbW0vIiB4bWxuczpzdEV2dD0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL3NUeXBlL1Jlc291cmNlRXZlbnQjIiB4bXA6Q3JlYXRvclRvb2w9IkFkb2JlIFBob3Rvc2hvcCAyMi4wIChXaW5kb3dzKSIgeG1wOkNyZWF0ZURhdGU9IjIwMjQtMDgtMjhUMTk6NTI6MTgrMDM6MDAiIHhtcDpNb2RpZnlEYXRlPSIyMDI0LTEyLTIwVDExOjE4OjI4KzAzOjAwIiB4bXA6TWV0YWRhdGFEYXRlPSIyMDI0LTEyLTIwVDExOjE4OjI4KzAzOjAwIiBkYzpmb3JtYXQ9ImltYWdlL3BuZyIgcGhvdG9zaG9wOkNvbG9yTW9kZT0iMyIgeG1wTU06SW5zdGFuY2VJRD0ieG1wLmlpZDoxOWY0ODBiNi1iM2EyLTRkNDctYjY3Yy0wY2I5NDY5YWIwZTkiIHhtcE1NOkRvY3VtZW50SUQ9ImFkb2JlOmRvY2lkOnBob3Rvc2hvcDo0MzY0MTFmZS0yMzJlLTNlNGItYmY3Zi00Nzg5NDk2NjBlMmIiIHhtcE1NOk9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDo3YTg0YzYzNS00ZjdhLTllNGUtYTA4ZS0wOTI3M2I3OGE5YTciPiA8eG1wTU06SGlzdG9yeT4gPHJkZjpTZXE+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJjcmVhdGVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOjdhODRjNjM1LTRmN2EtOWU0ZS1hMDhlLTA5MjczYjc4YTlhNyIgc3RFdnQ6d2hlbj0iMjAyNC0wOC0yOFQxOTo1MjoxOCswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIDIyLjAgKFdpbmRvd3MpIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJzYXZlZCIgc3RFdnQ6aW5zdGFuY2VJRD0ieG1wLmlpZDoxOWY0ODBiNi1iM2EyLTRkNDctYjY3Yy0wY2I5NDY5YWIwZTkiIHN0RXZ0OndoZW49IjIwMjQtMTItMjBUMTE6MTg6MjgrMDM6MDAiIHN0RXZ0OnNvZnR3YXJlQWdlbnQ9IkFkb2JlIFBob3Rvc2hvcCAyMi4wIChXaW5kb3dzKSIgc3RFdnQ6Y2hhbmdlZD0iLyIvPiA8L3JkZjpTZXE+IDwveG1wTU06SGlzdG9yeT4gPC9yZGY6RGVzY3JpcHRpb24+IDwvcmRmOlJERj4gPC94OnhtcG1ldGE+IDw/eHBhY2tldCBlbmQ9InIiPz4baN+oAAAetElEQVR4nO3YwQkAIBDAMHX/nc8lBKEkE/TdPTMLAAAAAGg5vwMAAAAAgPeMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDoAuM8C22WmIJlAAAAAElFTkSuQmCC) center/cover no-repeat
}

/* -radial-d813e184.svg- */
#app .player-interaction__container {
    background: url(data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iNTkwIiBoZWlnaHQ9IjU5MCIgdmlld0JveD0iMCAwIDU5MCA1OTAiIGZpbGw9Im5vbmUiIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyI+DQo8cGF0aCBkPSJNNDE2LjYwNyAxLjE2Nzk3TDM2Mi4zNzEgMTMyLjIxNU0xNzMuMzk0IDU4OC44MjdMMjI3LjY4OSA0NTcuNjM2TTEuMTcwOSAxNzMuMzkxTDEzMi4yNDIgMjI3LjYzN001ODguNzU4IDE3My4yMThMNDU3LjgxOCAyMjcuNU0xLjI0MjUxIDQxNi43NzdMMTMyLjQ5OSAzNjIuMzY0TTE3My4yMjEgMS4yMzk1NkwyMjcuNjM2IDEzMi41IiBzdHJva2U9IiNGNEYxRTEiIHN0cm9rZS1vcGFjaXR5PSIwLjQiLz4NCjxwYXRoIGQ9Ik01ODguODMxIDQxNi42MDVMNDU3Ljc2MyAzNjIuMzU5TTQxNi43ODIgNTg4Ljc1NkwzNjIuNDQ5IDQ1Ny42OTQiIHN0cm9rZT0iI0Y0RjFFMSIgc3Ryb2tlLW9wYWNpdHk9IjAuNCIvPg0KPC9zdmc+DQo=) center/cover no-repeat
}

/* -bg_mobile-ec8a6a73.png- */
#app .player-interaction_mobile .player-interaction__container:before {
    background: url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAABP4AAAQ4CAYAAACZsRJpAAABN2lDQ1BBZG9iZSBSR0IgKDE5OTgpAAAokZWPv0rDUBSHvxtFxaFWCOLgcCdRUGzVwYxJW4ogWKtDkq1JQ5ViEm6uf/oQjm4dXNx9AidHwUHxCXwDxamDQ4QMBYvf9J3fORzOAaNi152GUYbzWKt205Gu58vZF2aYAoBOmKV2q3UAECdxxBjf7wiA10277jTG+38yH6ZKAyNguxtlIYgK0L/SqQYxBMygn2oQD4CpTto1EE9AqZf7G1AKcv8ASsr1fBBfgNlzPR+MOcAMcl8BTB1da4Bakg7UWe9Uy6plWdLuJkEkjweZjs4zuR+HiUoT1dFRF8jvA2AxH2w3HblWtay99X/+PRHX82Vun0cIQCw9F1lBeKEuf1UYO5PrYsdwGQ7vYXpUZLs3cLcBC7dFtlqF8hY8Dn8AwMZP/fNTP8gAAAAJcEhZcwAACxMAAAsTAQCanBgAAAXIaVRYdFhNTDpjb20uYWRvYmUueG1wAAAAAAA8P3hwYWNrZXQgYmVnaW49Iu+7vyIgaWQ9Ilc1TTBNcENlaGlIenJlU3pOVGN6a2M5ZCI/PiA8eDp4bXBtZXRhIHhtbG5zOng9ImFkb2JlOm5zOm1ldGEvIiB4OnhtcHRrPSJBZG9iZSBYTVAgQ29yZSA2LjAtYzAwMiA3OS4xNjQ0ODgsIDIwMjAvMDcvMTAtMjI6MDY6NTMgICAgICAgICI+IDxyZGY6UkRGIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyI+IDxyZGY6RGVzY3JpcHRpb24gcmRmOmFib3V0PSIiIHhtbG5zOnhtcD0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wLyIgeG1sbnM6ZGM9Imh0dHA6Ly9wdXJsLm9yZy9kYy9lbGVtZW50cy8xLjEvIiB4bWxuczpwaG90b3Nob3A9Imh0dHA6Ly9ucy5hZG9iZS5jb20vcGhvdG9zaG9wLzEuMC8iIHhtbG5zOnhtcE1NPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvbW0vIiB4bWxuczpzdEV2dD0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL3NUeXBlL1Jlc291cmNlRXZlbnQjIiB4bXA6Q3JlYXRvclRvb2w9IkFkb2JlIFBob3Rvc2hvcCAyMi4wIChXaW5kb3dzKSIgeG1wOkNyZWF0ZURhdGU9IjIwMjQtMDgtMjhUMTk6NTI6MjErMDM6MDAiIHhtcDpNb2RpZnlEYXRlPSIyMDI0LTEyLTIwVDExOjE5OjE1KzAzOjAwIiB4bXA6TWV0YWRhdGFEYXRlPSIyMDI0LTEyLTIwVDExOjE5OjE1KzAzOjAwIiBkYzpmb3JtYXQ9ImltYWdlL3BuZyIgcGhvdG9zaG9wOkNvbG9yTW9kZT0iMyIgeG1wTU06SW5zdGFuY2VJRD0ieG1wLmlpZDowODdmY2M4NS1mYWJlLTQxNGMtYmExMy0zNjk1NWFmOTgxMzYiIHhtcE1NOkRvY3VtZW50SUQ9ImFkb2JlOmRvY2lkOnBob3Rvc2hvcDpkNzhlY2ViYi01NWY4LTFjNDMtOGZkOS02N2RlNjgzYTYzZGIiIHhtcE1NOk9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDo5MDFhNDIxYS1mYjI4LWJlNDQtOGZiMS1hMDE0OGJlOTZkNjAiPiA8eG1wTU06SGlzdG9yeT4gPHJkZjpTZXE+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJjcmVhdGVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOjkwMWE0MjFhLWZiMjgtYmU0NC04ZmIxLWEwMTQ4YmU5NmQ2MCIgc3RFdnQ6d2hlbj0iMjAyNC0wOC0yOFQxOTo1MjoyMSswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIDIyLjAgKFdpbmRvd3MpIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJzYXZlZCIgc3RFdnQ6aW5zdGFuY2VJRD0ieG1wLmlpZDowODdmY2M4NS1mYWJlLTQxNGMtYmExMy0zNjk1NWFmOTgxMzYiIHN0RXZ0OndoZW49IjIwMjQtMTItMjBUMTE6MTk6MTUrMDM6MDAiIHN0RXZ0OnNvZnR3YXJlQWdlbnQ9IkFkb2JlIFBob3Rvc2hvcCAyMi4wIChXaW5kb3dzKSIgc3RFdnQ6Y2hhbmdlZD0iLyIvPiA8L3JkZjpTZXE+IDwveG1wTU06SGlzdG9yeT4gPC9yZGY6RGVzY3JpcHRpb24+IDwvcmRmOlJERj4gPC94OnhtcG1ldGE+IDw/eHBhY2tldCBlbmQ9InIiPz5+HzAqAAAetElEQVR4nO3YwQkAIBDAMHX/nc8lBKEkE/TdPTMLAAAAAGg5vwMAAAAAgPeMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDI+AMAAACAIOMPAAAAAIKMPwAAAAAIMv4AAAAAIMj4AwAAAIAg4w8AAAAAgow/AAAAAAgy/gAAAAAgyPgDAAAAgCDjDwAAAACCjD8AAAAACDL+AAAAACDoAuM8C22WmIJlAAAAAElFTkSuQmCC) center/cover no-repeat
}

/* -wide_radial-a1949bda.svg- */
#app .player-interaction-layer {
    background: url(data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iOTIwIiBoZWlnaHQ9IjkyMCIgdmlld0JveD0iMCAwIDkyMCA5MjAiIGZpbGw9Im5vbmUiIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyI+DQo8cGF0aCBkPSJNNDYwLjgwMyAwTDQ2MC41NTUgMTQyTTkxOS45OTggNDYwLjgwM0w3NzkgNDYwLjU1N003ODQuNjk5IDc4NS44MzZMNjg1LjIxMSA2ODZNNzg1LjgzNiAxMzUuMjk5TDY4NS41IDIzNS4yODVNNjM2Ljc2MSAzNS4zMTY5TDU4Mi4zNjggMTY2TTg4NC42ODEgNjM2Ljc2Mkw3NTQuNSA1ODIuNTc3TTYzNS4zMDUgODg1LjI4NUw1ODEuMzk1IDc1NC41TTg4NS4yODUgMjg0LjY5M0w3NTUgMzM4LjM5OCIgc3Ryb2tlPSIjRjRGMUUxIiBzdHJva2Utb3BhY2l0eT0iMC4yNSIvPg0KPHBhdGggZD0iTTQ2MC44MDMgOTE5Ljk5OEw0NjAuNTU1IDc3Ny45OTlNLTAuMDAwMjQ0MTQxIDQ2MC44MDJMMTQwLjk5OCA0NjAuNTU2TTEzNS4yOTkgNzg1LjgzNkwyMzQuNzg3IDY4NS45OTlNMTM0LjE2MiAxMzUuMjk4TDIzNC40OTggMjM1LjI4NU0yODMuMjM3IDM1LjMxNjRMMzM3LjYzIDE2NS45OTlNMzUuMzE2OCA2MzYuNzYxTDE2NS40OTggNTgyLjU3Nk0yODQuNjkzIDg4NS4yODRMMzM4LjYwNCA3NTQuNDk5TTM0LjcxMzYgMjg0LjY5M0wxNjQuOTk4IDMzOC4zOTciIHN0cm9rZT0iI0Y0RjFFMSIgc3Ryb2tlLW9wYWNpdHk9IjAuMjUiLz4NCjwvc3ZnPg0K) center/contain no-repeat
}

#app .player-interaction__inner {
    background: rgba(0, 0, 0, 0.8);
    border: .09vh solid #ffffffcd
}

#app .player-interaction-layer {
    background: rgba(0, 0, 0, 0.8);
    border: none
}

#app .player-interaction__container {
    background: rgba(0, 0, 0, 0.8);
    border: none
}

#app .player-interaction__icon,
.player-interaction__icon_active {
    fill: white !important
}

#app .player-interaction__title,
.player-interaction__title_active {
    color: #ffffff !important
}

#app .player-interaction__container:after,
.player-interaction__container:before {
    background: 0 0 !important
}

#app .player-interaction-favorite {
    background: rgba(0, 0, 0, 0.8)
}

#app .player-interaction-favorite:hover {
    background: rgba(63, 63, 63, .8)
}

#app .container {
    background: rgba(0, 0, 0, 0.8)
}

#app .vue3-slider .track-filled,
.vue3-slider .handle {
    background-color: #ffffff !important
}

#app .player-interaction__icon {
    fill: white
}

/* ------- Меню заправки ------- */
#app .fuel__container {
    background: rgba(0, 0, 0, 0.8)
}

#app .fuel__button .text:before {
    background: url(data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMTMiIGhlaWdodD0iMTAiIHZpZXdCb3g9IjAgMCAxMyAxMCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4NCjxwYXRoIGQ9Ik0xMS40NTEgMUw0LjQ4NCA3Ljg0OEwxIDQuNDI0IiBzdHJva2U9ImJsYWNrIiBzdHJva2Utd2lkdGg9IjIiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIvPg0KPC9zdmc+DQo=) center/contain no-repeat !important
}

#app .fuel__container:before {
    opacity: 0
}

#app .fuel__container {
    padding: 3.33vh 2.96vh
}

#app .fuel__title {
    font-size: 2.04vh;
    line-height: 1.94vh;
    color: #fff;
    text-align: left
}

#app .fuel__close {
    left: auto !important;
    top: -.5vh !important;
    right: 0;
    display: flex;
    flex-direction: row-reverse;
    gap: .5vh
}

#app .fuel__close:hover img {
    filter: drop-shadow(0 0 8px #ffffff80) !important
}

#app .fuel__fill .range-slider-fill {
    background-color: #fff !important
}

#app .fuel__fill .range-slider-knob {
    background: #fff !important
}

#app .fuel__fill-data .text {
    color: hsla(0, 0%, 100%, .65) !important
}

#app .fuel__fill-data .value {
    color: #fff !important
}

#app .fuel__class-col.selected,
.fuel__class-col:hover {
    background: #fff !important;
    box-shadow: 0 12px 22px #ffffff14 !important;
    color: rgba(0, 0, 0, 0.8) !important
}

#app .fuel__button {
    background: linear-gradient(185.93deg, #fff -22.13%, #e6e6e6 122.51%) !important;
    color: rgba(0, 0, 0, 0.8) !important
}

#app .fuel__button:hover {
    box-shadow: 0 6px 20px #ffffff40 !important
}

/* ------- Без сознания ------- */
#app .death-waves {
    background-image: none
}

#app .death_mobile .death-bg-lines_danger {
    background-image: none
}

#app .death_mobile .death-bg-lines {
    background-image: none
}

#app .death {
    font-style: italic;
    background: rgba(0, 0, 0, 0) !important
}

#app .death-timer {
    font-style: italic
}
/* <<CAPTURE_TABLE_PLACEHOLDER>> */
    body .authorization{background:0 0}#app .authorization{background-image:url();background-size:auto 100vh}
        `;
        document.head.appendChild(hudStyleElement);

        const hudElement = document.createElement("div");
        hudElement.id = 'OldHudContainer';
        hudElement.innerHTML = `
      <div class="Old-Fixed-Hud">
        <div class="Old-Fixed-HudTop">
          <div class="Old-Fixed-Logo">
            <img src="${hudResourcePaths.serverLogos[1]}">
            <div class="Old-Fixed-Bonus">x3</div>
          </div>
          <div class="Old-Fixed-Main">
            <div class="Old-Fixed-Params">
              <div class="Old-Fixed-Cash"><img src="${hudResourcePaths.imageAssets.cash}"><span>0</span></div>
              <div class="Old-Fixed-Params__all">
                <div class="Old-Fixed-Param health">
                  <img src="${hudResourcePaths.imageAssets.health}" class="old-param__icon">
                  <div class="Old-Param-Progress">
                    <div class="Old-Progress__Values" style="width:100%"><img src="${hudResourcePaths.imageAssets.circle}" class="circle"></div>
                  </div>
                  <span class="Old-Param-Values">100</span>
                </div>
                <div class="Old-Fixed-Param armour">
                  <img src="${hudResourcePaths.imageAssets.armour}" class="old-param__icon">
                  <div class="Old-Param-Progress">
                    <div class="Old-Progress__Values" style="width:0%"><img src="${hudResourcePaths.imageAssets.circle}" class="circle"></div>
                  </div>
                  <span class="Old-Param-Values">0</span>
                </div>
                <div class="Old-Fixed-Param hunger">
                  <img src="${hudResourcePaths.imageAssets.hunger}" class="old-param__icon">
                  <div class="Old-Param-Progress">
                    <div class="Old-Progress__Values" style="width:100%"><img src="${hudResourcePaths.imageAssets.circle}" class="circle"></div>
                  </div>
                  <span class="Old-Param-Values">100</span>
                </div>
                <div class="Old-Fixed-Param breath">
                  <img src="${hudResourcePaths.imageAssets.breath}" class="old-param__icon">
                  <div class="Old-Param-Progress">
                    <div class="Old-Progress__Values" style="width:100%"><img src="${hudResourcePaths.imageAssets.circle}" class="circle"></div>
                  </div>
                  <span class="Old-Param-Values">100</span>
                </div>
              </div>
            </div>
            <div class="Old-Fixed-Weapon">
              <img src="${hudResourcePaths.imageAssets.wanted_back}" class="Old-Fixed-Weapon_back">
              <img src="${hudResourcePaths.weaponIcons[0]}" class="Old-Fixed-Weapon_icon">
              <div class="Old-Fixed-Weapon_ammo"><span class="Ammo-in-clip">0</span><span class="Ammo-full">/0</span></div>
            </div>
          </div>
          <div class="Old-Fixed-Wanted">
            <img src="${hudResourcePaths.imageAssets.weapon_back}" class="Old-Fixed-Wanted_back">
            <div class="Wanted_row">
              <img src="${hudResourcePaths.imageAssets.inactive_wanted}">
              <img src="${hudResourcePaths.imageAssets.inactive_wanted}">
              <img src="${hudResourcePaths.imageAssets.inactive_wanted}">
              <img src="${hudResourcePaths.imageAssets.inactive_wanted}">
              <img src="${hudResourcePaths.imageAssets.inactive_wanted}">
              <img src="${hudResourcePaths.imageAssets.inactive_wanted}">
            </div>
          </div>
        </div>
        <div class="Old-Fixed-HudBottom">
          <div class="Old-Fixed-Freeze">
            <span class="Old-Fixed-Freeze_text">Freeze:</span>
            <span class="Old-Fixed-Freeze_value">100</span>
          </div>
        </div>
      </div>
    `;
        document.body.appendChild(hudElement);
        hudElements.push(hudElement);
    }

    const hudUpdateHandlers = {
        show: (value) => {
            const hudEl = document.querySelector(".Old-Fixed-Hud");
            if (hudEl) hudEl.style.display = +value >= 1 ? "" : "none";
        },
        showBars: (value) => {
            hudUpdateHandlers.show(value);
        },
        weapon: (value) => {
            const weaponIcon = document.querySelector(".Old-Fixed-Weapon_icon");
            if (weaponIcon) {
                const weaponSrc = hudResourcePaths.weaponIcons[value];
                if (weaponSrc !== undefined) {
                    weaponIcon.src = weaponSrc;
                }
            }
            const ammoEls = document.querySelectorAll(".Old-Fixed-Weapon_ammo span");
            if (ammoEls) {
                ammoEls.forEach(el => {
                    if (el) el.style.display = value >= 16 ? "" : "none";
                });
            }
        },
        health: (value) => {
            refreshParameterDisplay("health", value);
        },
        armour: (value) => {
            refreshParameterDisplay("armour", value);
        },
        hunger: (value) => {
            refreshParameterDisplay("hunger", value);
        },
        breath: (value) => {
            const breathWrapper = document.querySelector(".Old-Fixed-Param.breath .Old-Param-Progress")?.parentElement;
            if (breathWrapper) breathWrapper.style.display = value < 99 ? "" : "none";
            refreshParameterDisplay("breath", value);
        },
        bonus: (bonusValue) => {
            const bonusEl = document.querySelector(".Old-Fixed-Bonus");
            if (bonusEl) {
                if (bonusValue <= 1) {
                    bonusEl.style.display = "none";
                } else {
                    bonusEl.style.display = "";
                    bonusEl.textContent = `x${bonusValue}`;
                }
            }
        },
        server: (serverId) => {
            const serverWrapper = document.querySelector(".Old-Fixed-Logo img");
            if (serverWrapper) {
                if (serverId <= 0) {
                    serverWrapper.style.display = "none";
                } else {
                    serverWrapper.style.display = "";
                    const serverLogo = hudResourcePaths.serverLogos[serverId];
                    if (serverLogo) {
                        serverWrapper.src = serverLogo;
                    }
                }
            }
        },
        money: (value) => {
            const moneyEl = document.querySelector(".Old-Fixed-Cash span");
            if (moneyEl) moneyEl.textContent = formatNumberWithDots(value);
        },
        wanted: (value) => {
            const wantedIcons = document.querySelectorAll(".Wanted_row img");
            for (let i = 0; i < wantedIcons.length; i++) {
                wantedIcons[i].src = (i < value)
                    ? hudResourcePaths.imageAssets.active_wanted
                    : hudResourcePaths.imageAssets.inactive_wanted;
            }
            const wantedWrapper = document.querySelector(".Old-Fixed-Wanted");
            if (wantedWrapper) {
                wantedWrapper.style.display = (value > 0) ? "" : "none";
            }
        },
        ammoInClip: (value) => {
            const inClipEl = document.querySelector(".Ammo-in-clip");
            if (inClipEl) inClipEl.textContent = value;
        },
        totalAmmo: (value) => {
            const totalAmmoEl = document.querySelector(".Ammo-full");
            if (totalAmmoEl) totalAmmoEl.textContent = " " + value;
        },
        freeze: (value) => {
            const freezeValueEl = document.querySelector(".Old-Fixed-Freeze_value");
            if (freezeValueEl) {
                const formattedValue = String(value).padStart(3, '0');
                freezeValueEl.textContent = formattedValue;
            }
        },
    };

    function handleHudDataUpdate(type, value) {
        setTimeout(() => {
            if (loadingNotification) {
                loadingNotification.style.opacity = '0';
                setTimeout(() => {
                    if (loadingNotification && loadingNotification.parentNode) {
                        loadingNotification.remove();
                    }
                }, 2500);
                loadingNotification = null;
            }
        }, 1000);

        if (hudUpdateHandlers[type]) {
            hudUpdateHandlers[type](value);
        }
    }

    function refreshParameterDisplay(paramClass, value) {
        const paramElement = document.querySelector(`.Old-Fixed-Param.${paramClass}`);
        if (paramElement) {
            const progressBar = paramElement.querySelector(".Old-Progress__Values");
            const valueText = paramElement.querySelector(".Old-Param-Values");
            if (progressBar) progressBar.style.width = `${value}%`;
            if (valueText) valueText.textContent = value;
        }
    }

    function setupHudDataBridge() {
        let attempts = 0;
        const maxAttempts = 100;
        const checkInterval = setInterval(() => {
            attempts++;
            if (attempts > maxAttempts) {
                clearInterval(checkInterval);
                console.warn('HUD initialization timeout: window.interface not available');
                return;
            }
            if (typeof window.interface === "function" && window.interface("Hud").info) {
                clearInterval(checkInterval);
                const hudInfo = window.interface("Hud").info;
                let clonedHudInfo;
                try {
                    clonedHudInfo = JSON.parse(JSON.stringify(hudInfo));
                } catch (e) {
                    console.error('Failed to clone hudInfo:', e);
                    return;
                }

                window.interface("Hud").info = new Proxy(clonedHudInfo, {
                    set(target, prop, value) {
                        if (target[prop] !== value) {
                            target[prop] = value;
                            handleHudDataUpdate(prop, value);
                        }
                        return Reflect.set(target, prop, value);
                    }
                });

                window.interface("Hud").setServer = (serverId) => {
                    handleHudDataUpdate("server", serverId);
                    window.interface("Hud").server = serverId;
                };

                window.interface("Hud").setBonus = (bonusValue) => {
                    handleHudDataUpdate("bonus", bonusValue);
                    window.interface("Hud").bonus = bonusValue;
                };


                buildHudInterface();


                const props = ['health', 'armour', 'hunger', 'breath', 'money', 'wanted', 'ammoInClip', 'totalAmmo', 'freeze', 'weapon', 'show'];
                props.forEach(prop => {
                    if (prop in hudInfo && hudUpdateHandlers[prop]) {
                        hudUpdateHandlers[prop](hudInfo[prop]);
                    }
                });

                if ('server' in window.interface("Hud")) hudUpdateHandlers.server(window.interface("Hud").server);
                if ('bonus' in window.interface("Hud")) hudUpdateHandlers.bonus(window.interface("Hud").bonus);
            }
        }, 100);
    }

    setupHudDataBridge();
    window.handleHudDataUpdate = handleHudDataUpdate;
}

initializeMainHudSystem();

// ============= НАСТРОЙКА РАДАРА =============
(function initRadar() {
    let radarStyleElement = null;
    let currentRadarType = 1;

    const radarStyles = document.createElement('style');
    radarStyles.textContent = `
        #radar-settings {
            position: fixed !important;
            top: 50% !important;
            left: 50% !important;
            transform: translate(-50%, -50%) scale(0.9) !important;
            background: rgba(40, 40, 45, 0.98) !important;
            border: none !important;
            border-radius: 16px !important;
            padding: 0 !important;
            width: 500px !important;
            max-width: 90vw !important;
            box-shadow: 0 10px 40px rgba(0, 0, 0, 0.7) !important;
            z-index: 10000001 !important;
            opacity: 0 !important;
            pointer-events: none !important;
            transition: all 0.3s ease !important;
            overflow: hidden !important;
        }
        
        #radar-settings.active {
            opacity: 1 !important;
            transform: translate(-50%, -50%) scale(1) !important;
            pointer-events: all !important;
        }
        
        #radar-settings * {
            pointer-events: all !important;
        }
        
        #radar-settings-overlay {
            position: fixed !important;
            top: 0 !important; 
            left: 0 !important;
            width: 100% !important; 
            height: 100% !important;
            background: rgba(0, 0, 0, 0.9) !important;
            z-index: 10000000 !important;
            opacity: 0 !important;
            pointer-events: none !important;
            transition: opacity 0.3s ease !important;
        }
        
        #radar-settings-overlay.active {
            opacity: 1 !important;
            pointer-events: all !important;
        }
        
        .radar-settings-title {
            color: #ffffff !important;
            font-family: 'GothamPro Bold Italic', sans-serif !important;
            font-size: 32px !important;
            font-style: italic !important;
            padding: 30px 40px 20px !important;
            margin: 0 !important;
            text-align: left !important;
            border-bottom: 1px solid rgba(255, 255, 255, 0.1) !important;
            text-transform: uppercase !important;
        }
        
        .radar-settings-content {
            padding: 15px 0 !important;
        }
        
        .radar-setting-row {
            padding: 18px 40px !important;
            background: rgba(50, 50, 55, 0.8) !important;
            border: none !important;
            border-radius: 0 !important;
            border-bottom: 1px solid rgba(255, 255, 255, 0.05) !important;
            transition: all 0.2s ease !important;
            cursor: pointer !important;
            position: relative !important;
        }
        
        .radar-setting-row:hover {
            background: rgba(60, 60, 65, 0.9) !important;
        }
        
        .radar-setting-row.selected {
            background: rgba(76, 175, 80, 0.25) !important;
            border-left: 4px solid #4CAF50 !important;
            padding-left: 36px !important;
        }
        
        .radar-setting-label {
            color: #ffffff !important;
            font-family: 'GothamPro Regular', sans-serif !important;
            font-size: 18px !important;
            margin: 0 !important;
            display: block !important;
            text-align: center !important;
        }
        
        .radar-setting-row.selected .radar-setting-label {
            color: #ffffff !important;
            font-weight: normal !important;
        }
        
        .radar-footer {
            padding: 20px 40px !important;
            background: rgba(30, 30, 35, 0.95) !important;
            border-top: 1px solid rgba(255, 255, 255, 0.1) !important;
            display: flex !important;
            justify-content: space-between !important;
            align-items: center !important;
        }
        
        .radar-footer-item {
            display: flex !important;
            align-items: center !important;
            gap: 8px !important;
            color: rgba(255, 255, 255, 0.8) !important;
            font-family: 'GothamPro Regular', sans-serif !important;
            font-size: 14px !important;
        }
        
        .radar-key {
            background: rgba(60, 60, 65, 0.9) !important;
            border: 1px solid rgba(255, 255, 255, 0.2) !important;
            border-radius: 4px !important;
            padding: 4px 10px !important;
            font-family: 'GothamPro Medium', sans-serif !important;
            font-size: 12px !important;
            color: #ffffff !important;
            min-width: 60px !important;
            text-align: center !important;
        }
    `;
    document.head.appendChild(radarStyles);

    const radarTypes = {
        1: {
            name: 'Прямоугольный',
            css: `
                #app .hud-radmir-radar__map { width: 26.3vh !important; height: 16.9vh !important; overflow: hidden; display: flex; justify-content: center; align-items: center; border-radius: 2vh; border: 0.65vh solid rgba(0, 0, 0, 0) !important }
                body #app .hud-radmir-radar__map { transition: .3s }
                #app .hud-hassle-map { width: 32vh !important; height: 32vh !important }
                #app .hud-radmir-radar__radar { width: 26.3vh; border-radius: 2vh }
                #app .hud-radmir-radar { left: 10.3vh; bottom: 4.03vh; transform-origin: left bottom; }
            `
        },
        2: {
            name: 'Овальный',
            css: `
                #app .hud-radmir-radar__map { width: 26.3vh !important; height: 16.9vh !important; overflow: hidden; display: flex; justify-content: center; align-items: center; border-radius: 100%; border: none }
                body #app .hud-radmir-radar__map { transition: .3s }
                #app .hud-hassle-map { width: 32vh !important; height: 32vh !important }
                #app .hud-radmir-radar__radar { width: 26.3vh }
                #app .hud-radmir-radar { left: 10.3vh; bottom: 4.03vh; transform-origin: left bottom; }
            `
        },
        3: {
            name: 'Круглый',
            css: `
                #app .hud-radmir-radar__map { width: 21.9vh !important; height: 21.9vh !important; overflow: hidden; display: flex; justify-content: center; align-items: center; border-radius: 100%; border: 0.65vh solid rgba(0, 0, 0, 0) !important }
                body #app .hud-radmir-radar__map { transition: .3s }
                #app .hud-hassle-map { width: 32vh !important; height: 32vh !important }
                #app .hud-radmir-radar__radar { width: 26.3vh; border-radius: 100% }
                #app .hud-radmir-radar { left: 10.2vh; transform-origin: left bottom; }
            `
        },
        4: {
            name: 'Квадратный',
            css: `
                #app .hud-radmir-radar__map { width: 21.9vh !important; height: 20.9vh !important; overflow: hidden; display: flex; justify-content: center; align-items: center; border-radius: 2vh; border: 0.65vh solid rgba(0, 0, 0, 0) !important }
                body #app .hud-radmir-radar__map { transition: .3s }
                #app .hud-hassle-map { width: 32vh !important; height: 32vh !important }
                #app .hud-radmir-radar__radar { width: 26.3vh; border-radius: 2vh }
                #app .hud-radmir-radar { left: 10.2vh; transform-origin: left bottom; }
            `
        }
    };

    const overlay = document.createElement('div');
    overlay.id = 'radar-settings-overlay';
    document.body.appendChild(overlay);

    const settingsDialog = document.createElement('div');
    settingsDialog.id = 'radar-settings';
    settingsDialog.innerHTML = `
        <div class="radar-settings-title">НАСТРОЙКА РАДАРА</div>
        <div class="radar-settings-content">
            <div class="radar-setting-row" data-type="1">
                <label class="radar-setting-label">1. Прямоугольный</label>
            </div>
            <div class="radar-setting-row" data-type="2">
                <label class="radar-setting-label">2. Овальный</label>
            </div>
            <div class="radar-setting-row" data-type="3">
                <label class="radar-setting-label">3. Круглый</label>
            </div>
            <div class="radar-setting-row" data-type="4">
                <label class="radar-setting-label">4. Квадратный</label>
            </div>
        </div>
        <div class="radar-footer">
            <div class="radar-footer-item">
                <span class="radar-key">↵ ENTER</span>
                <span>Выбрать</span>
            </div>
            <div class="radar-footer-item">
                <span class="radar-key">ESC</span>
                <span>Закрыть</span>
            </div>
        </div>
    `;
    document.body.appendChild(settingsDialog);

    function applyRadarType(type) {
        if (radarStyleElement) {
            radarStyleElement.remove();
        }

        radarStyleElement = document.createElement('style');
        radarStyleElement.id = 'custom-radar-style';
        radarStyleElement.textContent = radarTypes[type].css;
        document.head.appendChild(radarStyleElement);

        currentRadarType = type;

        const settingRows = settingsDialog.querySelectorAll('.radar-setting-row');
        settingRows.forEach(row => {
            row.classList.toggle('selected', parseInt(row.dataset.type) === type);
        });
    }

    setTimeout(() => {
        const settingRows = settingsDialog.querySelectorAll('.radar-setting-row');
        let selectedIndex = 0;
        let isOpen = false;

        function updateSelection() {
            settingRows.forEach((row, i) => {
                if (i === selectedIndex) {
                    row.classList.add('selected');
                } else {
                    row.classList.remove('selected');
                }
            });
        }

        function closeSettings() {
            settingsDialog.classList.remove('active');
            overlay.classList.remove('active');
            isOpen = false;

            document.body.style.cursor = 'none';
            if (typeof mp !== 'undefined') {
                mp.trigger('cef:cursor', false);
            }
        }

        function openSettings() {
            settingsDialog.classList.add('active');
            overlay.classList.add('active');
            selectedIndex = currentRadarType - 1;
            updateSelection();
            isOpen = true;

            document.body.style.cursor = 'default';
            if (typeof mp !== 'undefined') {
                mp.trigger('cef:cursor', true);
            }
        }

        window.addEventListener('keydown', (e) => {
            if (e.code === 'ShiftRight' || e.keyCode === 161) {
                e.preventDefault();
                if (!isOpen) {
                    openSettings();
                }
            }

            if (!isOpen) return;

            if (e.key === 'Escape' || e.keyCode === 27) {
                e.preventDefault();
                closeSettings();
                return;
            }

            if (e.key === 'ArrowDown' || e.keyCode === 40) {
                e.preventDefault();
                selectedIndex = (selectedIndex + 1) % settingRows.length;
                updateSelection();
            }

            if (e.key === 'ArrowUp' || e.keyCode === 38) {
                e.preventDefault();
                selectedIndex = (selectedIndex - 1 + settingRows.length) % settingRows.length;
                updateSelection();
            }

            if (e.key === 'Enter' || e.keyCode === 13) {
                e.preventDefault();
                const selectedType = parseInt(settingRows[selectedIndex].dataset.type);
                applyRadarType(selectedType);
                closeSettings();
            }
        });

        settingRows.forEach((row, index) => {
            row.addEventListener('click', () => {
                if (!isOpen) return;
                selectedIndex = index;
                const selectedType = parseInt(row.dataset.type);
                applyRadarType(selectedType);
                closeSettings();
            });

            row.addEventListener('mouseenter', () => {
                if (!isOpen) return;
                selectedIndex = index;
                updateSelection();
            });
        });
    }, 100);

    applyRadarType(1);
})();
(function () {
    if (window.__customSafeZoneInitialized) return;
    window.__customSafeZoneInitialized = true;

    const config = {
        text: ' ',
        iconImageURL: 'https://i.postimg.cc/T3nkT8sB/zone2.png',
        backgroundImage: 'https://i.postimg.cc/T3nkT8sB/zone2.png'    };
    window.forceSafeZoneUpdate = function() {
        updateSafeZoneElements();
    };

    const safeZoneStyles = document.createElement('style');
    safeZoneStyles.id = 'custom-safe-zone-styles';
    safeZoneStyles.textContent = `
        .hud-radmir-radar__safe-zone {
            position: absolute;
            top: -5.5vh;
            left: 50%;
            transform: translateX(-50%);
            display: flex;
            align-items: center;
            gap: 1vh;
            padding: 1vh 2vh;
            font-family: 'GothamPro Bold', sans-serif;
            font-size: 1.85vh;
            color: #f5eded;
            z-index: 10;
            pointer-events: none;
        }
        
        .hud-radmir-radar__safe-zone__bg {
            position: absolute;
            width: 100%;
            height: 100%;
            top: 0;
            left: 0;
            background: ${config.backgroundImage || 'linear-gradient(90deg, rgba(101, 196, 102, 0) 0%, rgba(255, 255, 255, 0.8) 50%, rgba(101, 196, 102, 0) 100%)'};
            filter: blur(1.5vh);
            border-radius: 2vh;
            z-index: -1;
        }
        
        .hud-radmir-radar__safe-zone__icon {
            width: 2.5vh;
            height: auto;
            flex-shrink: 0;
            z-index: 1;
        }
        
        .hud-radmir-radar__safe-zone__text {
            white-space: nowrap;
            z-index: 1;
            text-shadow: 0 0.2vh 0.4vh rgba(0, 0, 0, 0.5);
        }
    `;
    document.head.appendChild(safeZoneStyles);
    function updateSafeZoneElements() {
        const safeZoneContainers = document.querySelectorAll('.hud-radmir-radar__safe-zone');
        safeZoneContainers.forEach(container => {
            container.innerHTML = '';
            const bgDiv = document.createElement('div');
            bgDiv.className = 'hud-radmir-radar__safe-zone__bg';
            if (config.backgroundImage) {
                bgDiv.style.background = config.backgroundImage;
            }
            container.appendChild(bgDiv);
            const imgElement = document.createElement('img');
            imgElement.src = config.iconImageURL.trim();
            imgElement.className = 'hud-radmir-radar__safe-zone__icon';
            imgElement.alt = 'Safe Zone Icon';
            imgElement.onerror = function() {
                console.error('Failed to load image:', config.iconImageURL);
            };
            container.appendChild(imgElement);

            const textSpan = document.createElement('span');
            textSpan.className = 'hud-radmir-radar__safe-zone__text';
            textSpan.textContent = config.text;
            container.appendChild(textSpan);
        });
    }
    const observer = new MutationObserver((mutations) => {
        for (const mutation of mutations) {
            if (mutation.addedNodes.length > 0) {
                mutation.addedNodes.forEach(node => {
                    if (node.nodeType === Node.ELEMENT_NODE) {
                        if (node.classList?.contains('hud-radmir-radar__safe-zone') ||
                            node.querySelector?.('.hud-radmir-radar__safe-zone')) {
                            setTimeout(updateSafeZoneElements, 0);
                        }
                    }
                });
            }
        }
    });
    observer.observe(document.body, {
        childList: true,
        subtree: true
    });
    setTimeout(updateSafeZoneElements, 500);
})();
(function () {
    if (window.__greenZoneFixed) return;
    window.__greenZoneFixed = true;
    const hideStyle = document.createElement('style');
    hideStyle.id = '__hideGreenZoneStyle';
    hideStyle.textContent = `
        [class*="green"].__hidden-by-script,
        [class*="zone"].__hidden-by-script,
        .hud-radmir-greenzone.__hidden-by-script,
        .green-zone.__hidden-by-script,
        .gzone.__hidden-by-script,
        .map__greenzone.__hidden-by-script,
        .map-greenzone.__hidden-by-script,
        svg[class*="zone"].__hidden-by-script,
        svg[class*="green"].__hidden-by-script,
        #app .hud-circle-green.__hidden-by-script,
        #app .hud-round-green.__hidden-by-script {
            position: relative !important;
            transform: translateX(-100vw) !important;
            visibility: hidden !important;
            opacity: 0 !important;
        }
    `;
    document.head.appendChild(hideStyle);
    function hideOriginalZones() {
        const selectors = [
            '[class*="green"]',
            '[class*="zone"]',
            '.hud-radmir-greenzone',
            '.green-zone',
            '.gzone',
            '.map__greenzone',
            '.map-greenzone',
            'svg[class*="zone"]',
            'svg[class*="green"]',
            '#app .hud-circle-green',
            '#app .hud-round-green'
        ];
        const all = document.querySelectorAll(selectors.join(', '));
        all.forEach(el => el.classList.add('__hidden-by-script'));
    }
    function showOriginalZones() {
        const all = document.querySelectorAll('.__hidden-by-script');
        all.forEach(el => el.classList.remove('__hidden-by-script'));
    }
    const customZone = document.createElement('div');
    customZone.className = 'Old-Fixed-ZZ';
    customZone.innerHTML = `
        <img src="zzicon.png"
    style="width: 3.6vh; height: 4.5vh;">
    `;
    customZone.style.cssText = `
        position: absolute;
        left: 2%;
        bottom: 3vh;
        transform: translateX(-50%);
        display: none;
        z-index: 999999;
    `;
    document.body.appendChild(customZone);

    let attempts = 0;
    const maxAttempts = 100;
    const initInterval = setInterval(() => {
        attempts++;
        if (attempts > maxAttempts) {
            clearInterval(initInterval);
            console.warn('Green zone initialization timeout: window.interface not available');
            return;
        }
        if (typeof window.interface !== 'function') return;
        const hud = window.interface('Hud');
        if (!hud || !hud.showGreenZoneTab || !hud.hideGreenZoneTab) return;
        clearInterval(initInterval);

        const origShow = hud.showGreenZoneTab;
        const origHide = hud.hideGreenZoneTab;

        hud.showGreenZoneTab = function () {
            customZone.style.display = '';
            return origShow.apply(this, arguments);
        };
        hud.hideGreenZoneTab = function () {
            customZone.style.display = 'none';
            return origHide.apply(this, arguments);
        };
    }, 100);
})();