# 📅 SQL Randevu Sistemi (Windows Forms)

## 📌 Proje Hakkında

Bu proje, müşteri ve randevu yönetimini sağlamak amacıyla geliştirilmiş bir masaüstü uygulamasıdır.  
Kullanıcılar müşteri bilgilerini ekleyebilir, güncelleyebilir, silebilir ve randevu işlemlerini yönetebilir.

Proje, **C# Windows Forms + SQL Server** kullanılarak geliştirilmiş olup, temel veritabanı işlemlerini (CRUD) içermektedir.

---

## 🚀 Kullanılan Teknolojiler

- 💻 C# (Windows Forms)
- 🗄️ SQL Server
- 🔗 ADO.NET (SqlCommand, bağlantı işlemleri)
- 🧠 Katmanlı yapı mantığı (Form + veri erişim sınıfları)

---

## 🧩 Proje Yapısı

Proje aşağıdaki ana bileşenlerden oluşmaktadır:

- **Anasayfa** → Uygulama giriş ekranı  
- **Musteri** → Müşteri işlemleri (ekle, sil, güncelle)  
- **Randevu** → Randevu yönetimi  
- **Yonetici / YoneticiAnasayfa** → Yönetici paneli  
- **musteriler.cs** → Veritabanı işlemleri  
- **connectionString.cs** → Veritabanı bağlantısı  
- **SglCommand.cs** → SQL komut işlemleri  

---

## ⚙️ Özellikler

- ➕ Müşteri ekleme  
- 🗑️ Müşteri silme  
- 🔄 Müşteri güncelleme  
- 📋 Müşteri listeleme (DataGridView)  
- 📅 Randevu oluşturma ve yönetme  
- 👨‍💼 Yönetici paneli  

---

## 🗂️ Veritabanı

Proje SQL Server kullanır.

### Örnek Tablo: `Musteriler`

| Alan | Tür |
|------|----|
| musteri_id | int (Primary Key) |
| musteri_adı | varchar |
| musteri_soyadi | varchar |
| musteri_cinsiyet | varchar |
| musteri_telefon | varchar |
| musteri_mail | varchar |

---

## 🛠️ Kurulum

1. Repoyu klonla:
   ```bash
   git clone https://github.com/Iremguler03/sqlRandevuSistemi.git
