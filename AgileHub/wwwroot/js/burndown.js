// Sayfadaki bütün <canvas data-burndown='...'> öğelerine burndown grafiği çizer (Chart.js 4).
// Veri _BurndownGrafigi.cshtml'de JSON olarak yazılır: { toplamStoryPoint, noktalar: [{ gun, ideal, kalan }] }.
// Renkler tema.css'teki --ah-* değişkenlerinden okunur; sayfada sabit renk yoktur.
(function () {
    'use strict';

    if (typeof Chart === 'undefined') {
        return;
    }

    var stil = getComputedStyle(document.documentElement);
    var sayi = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 1 });
    var hareketsiz = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    // Değişken tanımlı değilse undefined döner; Chart.js o zaman kendi varsayılanını kullanır.
    function renk(degisken) {
        return stil.getPropertyValue(degisken).trim() || undefined;
    }

    // "2026-12-03T00:00:00" → Date. Saat dilimine çevrilmesin diye metinden okunur.
    function tarih(iso) {
        var parca = iso.substring(0, 10).split('-');
        return new Date(Number(parca[0]), Number(parca[1]) - 1, Number(parca[2]));
    }

    // x ekseni: gg.aa
    function kisaTarih(iso) {
        var parca = iso.substring(0, 10).split('-');
        return parca[2] + '.' + parca[1];
    }

    function ciz(canvas) {
        var veri;
        try {
            veri = JSON.parse(canvas.dataset.burndown);
        } catch (e) {
            return;
        }

        var noktalar = veri.noktalar || [];
        var mavi = renk('--ah-mavi');
        var soluk = renk('--ah-soluk');
        var yazi = renk('--ah-yazi');
        var cizgi = renk('--ah-cizgi');

        new Chart(canvas, {
            type: 'line',
            data: {
                labels: noktalar.map(function (n) { return kisaTarih(n.gun); }),
                datasets: [
                    {
                        label: 'İdeal',
                        data: noktalar.map(function (n) { return n.ideal; }),
                        borderColor: soluk,
                        backgroundColor: soluk,
                        borderDash: [6, 4],
                        borderWidth: 2,
                        pointRadius: 0,
                        pointHoverRadius: 0
                    },
                    {
                        // null değerler çizilmez: çizgi bugün durur.
                        label: 'Kalan',
                        data: noktalar.map(function (n) { return n.kalan; }),
                        borderColor: mavi,
                        backgroundColor: mavi,
                        borderWidth: 2,
                        pointRadius: 3,
                        pointHoverRadius: 5,
                        spanGaps: false
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                animation: hareketsiz ? false : undefined,
                interaction: { mode: 'index', intersect: false },
                scales: {
                    x: {
                        title: { display: true, text: 'Gün', color: soluk },
                        // Dar ekranda (360 px) tarih etiketleri birbirine değmesin; sığmayanlar atlanır.
                        ticks: { color: soluk, maxRotation: 0, autoSkip: true, autoSkipPadding: 16, maxTicksLimit: 8 },
                        grid: { color: cizgi }
                    },
                    y: {
                        beginAtZero: true,
                        suggestedMax: veri.toplamStoryPoint,
                        title: { display: true, text: 'Kalan SP', color: soluk },
                        ticks: { color: soluk, precision: 0 },
                        grid: { color: cizgi }
                    }
                },
                plugins: {
                    legend: { labels: { color: yazi, boxHeight: 2 } },
                    tooltip: {
                        callbacks: {
                            title: function (ogeler) {
                                var nokta = noktalar[ogeler[0].dataIndex];
                                return tarih(nokta.gun).toLocaleDateString('tr-TR', { day: 'numeric', month: 'short' });
                            },
                            label: function (oge) {
                                return oge.dataset.label + ': ' + sayi.format(oge.parsed.y) + ' SP';
                            }
                        }
                    }
                }
            }
        });
    }

    document.querySelectorAll('canvas[data-burndown]').forEach(ciz);
})();
