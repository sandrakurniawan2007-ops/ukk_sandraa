<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>Informasi Pendaftaran</title>
<!-- Bootstrap CSS -->
<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
<style>

body {
      font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
      background: #f3f6f6;
      margin: 0;
      padding: 0;
    }
    .container {
      max-width: 900px;
      margin: 40px auto;
    }
    h2 {
  font-size: 28px;
  margin-top: 40px;   /* tambah jarak atas */
  margin-bottom: 5px;
  font-weight: bold;
  text-align: left; /* judul rata kiri */
}
    h2 span {
      color: #1f6feb;
    }
    .logo {
      margin: 20px 0;
    }
    .logo img {
      width: 180px;
      height: auto;
    }
    .card {
      background: #fff;
      padding: 30px;
      border-radius: 12px;
      box-shadow: 0 4px 10px rgba(0,0,0,0.1);
      display: inline-block;
      margin-bottom: 40px; /* jarak bawah */
    }
    
    .logo {
      text-align: center; /* hanya logo di tengah */
      margin: 20px 0;
    }

    .row {
      margin: 10px 0;
      display: flex;
    }
    .label {
      width: 220px;
      font-weight: 500;
    }
    .colon {
      width: 15px;
    }
    .value {
      flex: 1; }


.card i {
  font-size:50px;
  color:#062c47;
  margin-bottom:12px;
}
.card p {margin:0;font-size:15px;}

.teksbiru {
  font-size:30px;
  color:#2766ad;
  margin-bottom:12px;
}


/* SESI-5 */
   .accordion-button {
    background-color: #fff;
    color: #000;
  }

  /* Saat aktif (expanded) */
  .accordion-button:not(.collapsed) {
    background-color: #2766ad; 
    color: #fff;
  }

  /* Hilangkan garis biru saat fokus */
  .accordion-button:focus {
    box-shadow: none;
  }  

     /* MAPSSSSS */
.map-container {
      width: 300px;   /* lebar kotak map */
      height: 250px;  /* tinggi kotak map */
      border: 1px solid #ccc;
      border-radius: 8px;
      overflow: hidden;
      box-shadow: 0 2px 8px rgba(0,0,0,0.2);
    }
    iframe {
      width: 100%;
      height: 100%;
      border: 0;
    }
 :root{
      --maroon:#2766ad;
      --maroon-dark: #42b0f0;
      --accent: #ffffff;
      --muted: #ffffff;
    }
    *{box-sizing:border-box}
    body{font-family: Inter, system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", Arial; margin:0; background:#fff}

    /* Footer wrapper */
    .school-footer{
      background: linear-gradient(180deg,var(--maroon) 0%, var(--maroon-dark) 100%);
      color: rgb(255, 255, 255);
      padding: 48px 24px;
    }
    .container{max-width:1100px;margin:0 auto}

    .footer-grid{
      display:grid;
      grid-template-columns: 1fr 1fr 1fr 280px;
      gap:28px;
      align-items:start;
    }

    /* Logo / intro */
    .brand{
      display:flex;gap:12px;align-items:center
    }
    .brand img{width:64px;height:64px;object-fit:cover;border-radius:8px;background:var(--accent)}
    .brand h3{margin:0;font-size:1.1rem}
    .brand p{margin:6px 0 0;font-size:0.95rem;color:var(--accent)}

    /* Links */
    .links h4{margin:0 0 10px;font-size:0.95rem}
    .links ul{list-style:none;padding:0;margin:0}
    .links li{margin:8px 0;display:flex;align-items:center;gap:8px}
    .links i{color:var(--accent);font-size:0.85rem}
    .links a{color:var(--muted);text-decoration:none;font-size:0.95rem}
    .links a:hover{color:var(--accent);text-decoration:underline}

    /* Contact */
    .contact p{margin:6px 0;color:var(--muted);display:flex;align-items:center;gap:8px}
    .contact i{color:var(--accent);width:20px;text-align:center}

    /* Newsletter */
    .newsletter p{color:var(--muted);margin-bottom:12px}
    .newsletter form{display:flex;gap:8px}
    .newsletter input[type="email"]{flex:1;padding:10px 12px;border-radius:8px;border:0;font-size:0.95rem}
    .newsletter button{background:var(--accent);color:var(--maroon);padding:10px 14px;border-radius:8px;border:0;font-weight:700;cursor:pointer}
    .newsletter button:hover{opacity:0.95}

    /* Social icons simple */
    .socials{display:flex;gap:10px;margin-top:12px}
    .socials a{display:inline-flex;align-items:center;justify-content:center;width:36px;height:36px;border-radius:6px;background:rgba(255,255,255,0.08);color:white;text-decoration:none;font-size:1.2rem}

    /* Bottom bar */
    .footer-bottom{border-top:1px solid rgba(255,255,255,0.06);margin-top:32px;padding-top:20px;display:flex;flex-wrap:wrap;justify-content:space-between;gap:12px}
    .small{color:var(--muted);font-size:0.9rem}

    /* Responsive */
    @media (max-width:880px){
      .footer-grid{grid-template-columns:1fr 1fr}
      .newsletter{grid-column:span 2}
    }
    @media (max-width:560px){
      .footer-grid{grid-template-columns:1fr}
      .container{padding:0 12px}
      .footer-bottom{flex-direction:column;align-items:flex-start}
    }

       /* === CSS PRELOADER LOGO LOADING === */
    body, html {
      margin: 0;
      padding: 0;
      height: 100%;
      overflow: hidden; /* sembunyikan scroll saat loading */
    }

    #preloader {
      position: fixed;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background: #fff;
      display: flex;
      justify-content: center;
      align-items: center;
      z-index: 9999;
      flex-direction: column;
    }

    #preloader img {
      width: 120px;
      z-index: 2;
    }

    .spinner {
      position: absolute;
      width: 180px;
      height: 180px;
      border: 6px solid #ccc;
      border-top: 6px solid #007bff;
      border-radius: 50%;
      animation: spin 1.5s linear infinite;
    }

    @keyframes spin {
      0% { transform: rotate(0deg); }
      100% { transform: rotate(360deg); }
    }

    #content {
      display: none;
    }

</style>
</head>
<body>
  <!-- LOGO LOADING -->
<div id="preloader">
    <div class="spinner"></div>
    <img src="image/logo.png" alt="Logo">
  </div>
  <div id="content">
<nav class="navbar navbar-expand-lg navbar-light bg-light sticky-top shadow-sm">
    <div class="container">
        <a><img src="image/logo.png" alt="Logo" width="40" height="40" class="me-2"></a>
      <a class="navbar-brand fw-bold" href="#">SMKN4 Tasikmalaya</a>
      <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#nav">
        <span class="navbar-toggler-icon"></span>
      </button>
      <div class="collapse navbar-collapse" id="nav">
        <ul class="navbar-nav ms-auto">
          <li class="nav-item"><a class="nav-link" href="beranda.html">Beranda</a></li>
          <li class="nav-item dropdown"><a class="nav-link dropdown-toggle" href="#" data-bs-toggle="dropdown">Tentang Kami</a>
            <ul class="dropdown-menu">
              <li><a class="dropdown-item" href="profilsekolah.html">Profil Sekolah</a></li>
              <li><a class="dropdown-item" href="visi&misi.html">Visi & Misi</a></li>
              <li><a class="dropdown-item" href="sejarah.html">Sejarah</a></li>
              <li><a class="dropdown-item" href="kepalasekolah.html">Kepala Sekolah</a></li>
            </ul>
          </li>
          <li class="nav-item dropdown"><a class="nav-link dropdown-toggle" href="#" data-bs-toggle="dropdown">Kurikulum</a>
            <ul class="dropdown-menu">
              <li><a class="dropdown-item" href="visi&misi.html">Visi & Misi</a></li>
              <li><a class="dropdown-item" href="sejarah.html">Sejarah</a></li>
              <li><a class="dropdown-item" href="kepalasekolah.html">Kepala Sekolah</a></li>
            </ul>
          </li>
          <li class="nav-item dropdown"><a class="nav-link dropdown-toggle" href="#" data-bs-toggle="dropdown">Kesiswaan</a>
            <ul class="dropdown-menu">
              <li><a class="dropdown-item" href="organisasi.html">Organisasi</a></li>
              <li><a class="dropdown-item" href="ekstrakulikuler.html">Ekstrakulikuler</a></li>
            </ul>
          </li>
          <li class="nav-item"><a class="nav-link" href="galeri.html">Galeri</a></li>
          <li class="nav-item"><a class="nav-link" href="berita.html">Berita</a></li>
        </ul>
      </div>
    </div>
  </nav>

 <div class="container">
    <h2>Identitas <span>Sekolah</span></h2>
    <div class="logo">
      <img src="image/logo.png" alt="Logo SMKN 4">
    </div>
    <div class="card">
      <div class="row"><div class="label">Nama Sekolah</div><div class="colon">:</div><div class="value">SMK Negeri 4 Kota Tasikmalaya</div></div>
      <div class="row"><div class="label">NPSN</div><div class="colon">:</div><div class="value">20276063</div></div>
      <div class="row"><div class="label">Alamat</div><div class="colon">:</div><div class="value">Jl Depok RT 02 RW 05, Kelurahan Sukamenak, Kecamatan Purbaratu, Kota Tasikmalaya, Provinsi Jawa Barat</div></div>
      <div class="row"><div class="label">Telp/faks</div><div class="colon">:</div><div class="value">(0265) 7528981</div></div>
      <div class="row"><div class="label">Email</div><div class="colon">:</div><div class="value">info@smkn4-tsm.sch.id</div></div>
      <div class="row"><div class="label">Tahun Berdiri/Beroperasi</div><div class="colon">:</div><div class="value">2010</div></div>
      <div class="row"><div class="label">Nomor SK Pendirian</div><div class="colon">:</div><div class="value">420/9/SK-BPPT/2012</div></div>
      <div class="row"><div class="label">Tanggal SK Pendirian</div><div class="colon">:</div><div class="value">06 Februari 2012</div></div>
      <div class="row"><div class="label">Kepemilikan</div><div class="colon">:</div><div class="value">Pemerintah Daerah</div></div>
    </div>
  </div>
<!-- ====== Footer (mirip bagian bawah Alexiandra School) ====== -->
  <footer class="school-footer" aria-labelledby="footer-heading">
    <div class="container">
      <div class="footer-grid">

        <!-- About / Brand -->
        <div>
          <div class="brand">
            <img src="https://alexandriaschool.sch.id/wp-content/uploads/2024/01/logo.png" alt="Alexiandra School logo" onerror="this.style.display='none'"/>
            <div>
               <!-- MAPS -->
              <h3>Alamat</h3>
           <div class="map-container">
           <iframe
           src="https://www.google.com/maps?q=SMK%20Negeri%204%20Tasikmalaya&output=embed"
           allowfullscreen=""
           loading="lazy"
           referrerpolicy="no-referrer-when-downgrade">
          </iframe>
          </div>
            </div>
          </div>
        </div>
       <div class="contact" style="margin-top:14px">
        <h5>Kontak</h5>
            <p><i class="fa-solid fa-phone"></i>0265312059</p>
            <p><i class="fa-solid fa-envelope"></i>info@smkn4-tsm.sch.id</p>
        <h5>Media Sosial</h5>
            <div class="socials" aria-label="Social media">
            <a href="https://www.facebook.com/4smkn/" title="Facebook"><i class="fa-brands fa-facebook-f"></i></a>
            <a href="https://www.instagram.com/smkn4tsmofficial/?igsh=N3k1MTlyeXo4cW9q#" title="Instagram"><i class="fa-brands fa-instagram"></i></a>
            <a href="https://www.tiktok.com/@smkn4tasikmalaya?is_from_webapp=1&sender_device=pc" title="TikTok"><i class="fa-brands fa-tiktok"></i>
            <a href="https://www.youtube.com/@smkn4tasikmalayamediaoffic704" title="YouTube"><i class="fa-brands fa-youtube"></i></a>
          </div>
          </div>
        <!-- Quick Links -->
        <div class="links" aria-labelledby="links-heading">
          <h4 id="links-heading">Link Lainnya</h4>
          <ul>
            <li><i class="fa-solid fa-circle-chevron-right"></i><a href="https://www.kemdikbud.go.id/">Kemdikbud</a></li>
            <li><i class="fa-solid fa-circle-chevron-right"></i><a href="https://dapo.kemendikdasmen.go.id/">Dapodiknasmen</a></li>
            <li><i class="fa-solid fa-circle-chevron-right"></i><a href="https://psmk.jabarprov.go.id/">PSMK</a></li>
            <li><i class="fa-solid fa-circle-chevron-right"></i><a href="https://disdik.jabarprov.go.id/">Disdik Jabar</a></li>
          </ul>
        </div>

        <!-- Newsletter -->
        <div class="newsletter">
          <h4>Berlangganan Info</h4>
          <p>Masukkan email Anda untuk menerima info pendaftaran & kegiatan.</p>
          <form onsubmit="event.preventDefault();alert('Terima kasih! Email Anda telah disimpan.');">
            <input type="email" placeholder="alamat@email.com" required aria-label="Email untuk berlangganan">
            <button type="submit">Daftar</button>
          </form>

          <div style="margin-top:14px">
            <small class="small">Jam operasional: Senin - Jumat, 08:00 - 16:00</small>
          </div>
        </div>
      </div>
      <div class="footer-bottom">
        <div class="small">© <span id="year"></span> SMKN 4 Tasikmalaya.All right reserved.</div>
        <div class="small">Dikembangkan oleh Tim IT • Kebijakan Privasi • Syarat & Ketentuan</div>
      </div>
    </div>

    </div>
  </footer>
  <script>

 /* === JS PRELOADER LOGO LOADING === */
    window.addEventListener("load", function() {
      setTimeout(() => {
        document.getElementById("preloader").style.display = "none";
        document.getElementById("content").style.display = "block";
        document.body.style.overflow = "auto"; // aktifkan scroll
      }, 2000); // lama loading (ms)
    });

    // set current year
    document.getElementById('year').textContent = new Date().getFullYear();
  </script>

<!-- Bootstrap JS -->
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>