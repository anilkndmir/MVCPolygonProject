window.addEventListener("load", function () {

    // ✅ Login alert otomatik kapanma (3 saniye) + X ile kapanabilir
    const loginAlertEl = document.getElementById("loginAlert");
    if (loginAlertEl) {
        setTimeout(() => {
            try {
                if (window.bootstrap && bootstrap.Alert) {
                    bootstrap.Alert.getOrCreateInstance(loginAlertEl).close();
                } else {
                    loginAlertEl.remove();
                }
            } catch {
                loginAlertEl.remove();
            }
        }, 3000);
    }

    // Anti-forgery token oku (form içindeki gizli inputtan)
    const tokenInput = document.querySelector("#antiForgeryForm input[name='__RequestVerificationToken']");
    const antiForgeryToken = tokenInput ? tokenInput.value : null;

    // 1) Map + Layer
    const vectorSource = new ol.source.Vector();
    const vectorLayer = new ol.layer.Vector({ source: vectorSource });

    const map = new ol.Map({
        target: "map",
        layers: [
            new ol.layer.Tile({ source: new ol.source.OSM() }),
            vectorLayer
        ],
        view: new ol.View({
            center: ol.proj.fromLonLat([35, 39]),
            zoom: 6
        })
    });

    let draw = null;
    let lastDrawnGeoJson = null;

    const btnStart = document.getElementById("btnStartDraw");
    const btnStop = document.getElementById("btnStopDraw");
    const btnSave = document.getElementById("btnSavePolygon");
    const txtName = document.getElementById("polygonName");
    const errBox = document.getElementById("polygonSaveError");

    const modalEl = document.getElementById("polygonModal");
    const modal = new bootstrap.Modal(modalEl);

    // 2) Start drawing
    btnStart.addEventListener("click", () => {
        if (draw) return;

        draw = new ol.interaction.Draw({
            source: vectorSource,
            type: "Polygon"
        });

        map.addInteraction(draw);

        btnStart.disabled = true;
        btnStop.disabled = false;

        draw.on("drawend", function (evt) {
            const feature = evt.feature;
            lastDrawnGeoJson = new ol.format.GeoJSON().writeFeature(feature);

            errBox.classList.add("d-none");
            errBox.innerText = "";
            txtName.value = "";
            modal.show();
        });
    });

    // 3) Stop drawing
    btnStop.addEventListener("click", () => {
        if (!draw) return;

        map.removeInteraction(draw);
        draw = null;

        btnStart.disabled = false;
        btnStop.disabled = true;
    });

    // 4) Save polygon -> POST /Map/SavePolygon
    btnSave.addEventListener("click", async () => {
        errBox.classList.add("d-none");
        errBox.innerText = "";

        const name = (txtName.value || "").trim();

        if (!name || name.length < 2) {
            errBox.innerText = "Polygon adı en az 2 karakter olmalı.";
            errBox.classList.remove("d-none");
            return;
        }

        if (!lastDrawnGeoJson || lastDrawnGeoJson.length < 10) {
            errBox.innerText = "Geometri bulunamadı. Tekrar çiz.";
            errBox.classList.remove("d-none");
            return;
        }

        try {
            const res = await fetch("/Map/SavePolygon", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    ...(antiForgeryToken ? { "RequestVerificationToken": antiForgeryToken } : {})
                },
                body: JSON.stringify({
                    name: name,
                    geoJson: lastDrawnGeoJson
                })
            });

            if (!res.ok) {
                const data = await res.json().catch(() => null);
                const msg = (data && data.message) ? data.message : ("Hata: " + res.status);
                errBox.innerText = msg;
                errBox.classList.remove("d-none");
                return;
            }

            modal.hide();
            location.reload();

        } catch (e) {
            errBox.innerText = "İstek atılamadı: " + e;
            errBox.classList.remove("d-none");
        }
    });

    setTimeout(() => map.updateSize(), 200);
});
