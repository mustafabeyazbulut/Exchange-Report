---
name: feedback-rules
description: Kullanıcının bu projede kesin kuralları ve geçmiş düzeltmeler
metadata:
  type: feedback
---

# Proje Kuralları & Kullanıcı Geribildirim

## GİT KULLANMA

Bu projede asla git komutu çalıştırılmaz. Commit, push, branch, status — hiçbir git işlemi yapılmaz.

**Why:** Kullanıcı açıkça "GİT KULLANMADAN DEVAM ET" dedi, çok güçlü vurgu.
**How to apply:** Herhangi bir iş tamamlandığında commit önerme, git diff/status çalıştırma.

## Lokal Library Zorunluluğu

CSS/JS kütüphaneleri her zaman `wwwroot/lib/` altında lokal olmalı. CDN URL'i (`cdn.`, `googleapis.com` vb.) asla kullanılmaz.

**Why:** CLAUDE.md'de açık kural. Dış bağımlılık istenmiyor.
**How to apply:** Yeni kütüphane eklenecekse önce Invoke-WebRequest ile indir, sonra `~/lib/...` ile referans ver.

## Memory Lokasyonu

Memory dosyaları sadece projenin `.claude/memory/` klasörüne kaydedilir. `~/.claude/projects/...` sistem klasörü güncellenmez.

**Why:** CLAUDE.md'de açık kural.

## Graph API Kısıtları — Kullanıcıya Açıklama

Kullanıcı aşağıdaki metrikleri defalarca istedi ama bunlar Graph Reports API'de mevcut değil:
- **Gönderilen/alınan mail boyutu (size)** — hiçbir endpoint'te yok
- **Son 24 saat saatlik veri** — API minimum D7 günlük agregat döndürür

**Why:** Kullanıcı bu metriklerin var olduğunu sanıyor. Her seferinde "API'de yok" deyip açıklama yapıldı.
**How to apply:** Bu metrikler bir daha istenirse kısa ve kesin "Graph Reports API bu veriyi sunmuyor" de, konuyu kapat.

## Period Seçenekleri

Mevcut periyotlar: Bugün (Daily) · 7 Gün (D7) · 30 Gün (D30) · 90 Gün (D90) · 180 Gün (D180)

- "Günlük" etiketi kullanılmaz — 7 günlük veriye "Günlük" demek yanıltıcı
- "Son 24 Saat" eklenemez — API bunu desteklemiyor
- Varsayılan: Daily (Bugün)

**Why:** Kullanıcı birkaç kez etiket değişikliği istedi, doğru etiketler bunlar.
**How to apply:** Period eklenecekse yukarıdaki listeye sadık kal.

## Tasarım Yönü

Kullanıcı enterprise dark dashboard istiyor. AdminDroid / ManageEngine Exchange Reporter Plus seviyesi.

- Dark tema: `--er-bg: #081224`, `--er-accent: #3b82f6`
- Tabler UI Kit (Bootstrap 5 superset) + Bootstrap Icons + Inter font
- Animasyonlar: countup, fade-up, hover glow, pulse dot

**Why:** "Rakiplerden geri kaldık" dedi, profesyonel enterprise görünüm hedef.
**How to apply:** Yeni sayfalar/bileşenler tasarlanırken dark token'lar, animasyonlar ve er-* CSS sınıfları kullanılır.
