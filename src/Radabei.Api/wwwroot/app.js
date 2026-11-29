const map =L.map('map').setView([50.9375,6.9603],13);
L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
  attribution: '© OpenStreetMap',
  referrerPolicy: 'strict-origin-when-cross-origin'
}).addTo(map);
const markers = L.layerGroup().addTo(map);

async function loadBusinesses() {
    const response = await fetch('/api/businesses');
    // API'ye GET isteği at, cevabı bekle
    const businesses  =await response.json();

    const list=document.getElementById('list');
    list.innerHTML='';// sayfadaki id="list" kutusunu bul
    markers.clearLayers();// eski iğneleri sil (list'i boşaltmanın harita hâli)
    for (const b of businesses) {
        const li = document.createElement('li');
        li.textContent = b.name + ' - ' + b.address;
        list.appendChild(li);
        L.marker([b.latitude,b.longitude]).bindPopup(b.name).addTo(markers);        
    }
}

loadBusinesses();