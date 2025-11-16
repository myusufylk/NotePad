Notepad Uygulaması

Bu proje, C# Windows Forms kullanılarak geliştirilmiş basit bir metin editörü (Notepad) uygulamasıdır. Kullanıcıların metin dosyalarını açmasını, düzenlemesini ve kaydetmesini sağlar. Ayrıca font, yazı rengi ve arka plan rengi gibi özelleştirmeler de yapılabilir.

🚀 Özellikler

Dosya Açma: Bilgisayardaki .txt ve benzeri metin dosyalarını açabilirsiniz.

Dosya Kaydetme: Yazılan metni istediğiniz konuma kaydedebilirsiniz.

Font Değiştirme: Yazı tipini, boyutunu ve stilini değiştirebilirsiniz.

Yazı Rengi Değiştirme: Metnin rengini istediğiniz gibi ayarlayabilirsiniz.

Arkaplan Rengi Değiştirme: Metin alanının arka plan rengini değiştirebilirsiniz.

Çıkış: Uygulamayı kapatma özelliği.

📁 Kullanılan Sınıflar ve Bileşenler

OpenFileDialog: Dosya açma işlemleri

SaveFileDialog: Dosya kaydetme işlemleri

StreamReader: Dosya okuma

StreamWriter: Dosya yazma

ColorDialog: Renk seçimi

FontDialog: Font seçimi

RichTextBox: Metnin görüntülendiği ve düzenlendiği alan

📌 Kodun Çalışma Mantığı
Dosya Açma

Kullanıcı bir dosya seçtiğinde StreamReader ile satır satır okunur ve RichTextBox içine yazılır.

Dosya Kaydetme

Metin kutusundaki içerik StreamWriter aracılığıyla seçilen dosya yoluna kaydedilir.

Renk ve Font İşlemleri

Kullanıcının seçtiği renk ve font doğrudan RichTextBox özelliklerine aktarılır.

📷 Arayüz

Uygulama klasik bir Notepad tasarımına sahiptir. Menü çubuğu üzerinden tüm özelliklere erişilebilir.

🔧 Gereksinimler

.NET Framework veya .NET destekleyen bir Windows işletim sistemi

Visual Studio veya benzeri C# IDE

📦 Projenin Amacı

C# Windows Forms öğrenen kullanıcılar için temel dosya işlemleri, diyalog kutularının kullanımı ve RichTextBox kontrolü hakkında pratik sağlamaktır.
