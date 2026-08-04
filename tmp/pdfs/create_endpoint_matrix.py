from reportlab.lib import colors
from reportlab.lib.enums import TA_CENTER, TA_LEFT
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle, getSampleStyleSheet
from reportlab.lib.units import cm
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import (
    BaseDocTemplate, Frame, KeepTogether, PageBreak, Paragraph, Spacer,
    Table, TableStyle
)
import pypdfium2 as pdfium
from pathlib import Path

OUTPUT = r"C:\Users\Mustafa\source\repos\CafeManagementDDD\output\pdf\cafe-management-endpoint-yetki-matrisi-manager-v2.pdf"

pdfmetrics.registerFont(TTFont("Arial", r"C:\Windows\Fonts\arial.ttf"))
pdfmetrics.registerFont(TTFont("Arial-Bold", r"C:\Windows\Fonts\arialbd.ttf"))

NAVY = colors.HexColor("#123047")
TEAL = colors.HexColor("#0F766E")
MINT = colors.HexColor("#E7F5F2")
LIGHT = colors.HexColor("#F5F7FA")
GRID = colors.HexColor("#CBD5E1")
TEXT = colors.HexColor("#172033")

styles = getSampleStyleSheet()
styles.add(ParagraphStyle(name="TitleCustom", fontName="Arial-Bold", fontSize=23,
                          leading=28, textColor=NAVY, spaceAfter=8))
styles.add(ParagraphStyle(name="Subtitle", fontName="Arial", fontSize=10.5,
                          leading=15, textColor=colors.HexColor("#4B5563"), spaceAfter=15))
styles.add(ParagraphStyle(name="H2Custom", fontName="Arial-Bold", fontSize=14,
                          leading=18, textColor=NAVY, spaceBefore=7, spaceAfter=7))
styles.add(ParagraphStyle(name="BodyCustom", fontName="Arial", fontSize=8.4,
                          leading=11.5, textColor=TEXT))
styles.add(ParagraphStyle(name="Small", fontName="Arial", fontSize=7.2,
                          leading=9.3, textColor=TEXT))
styles.add(ParagraphStyle(name="TableHeader", fontName="Arial-Bold", fontSize=7.4,
                          leading=9.3, textColor=colors.white, alignment=TA_CENTER))
styles.add(ParagraphStyle(name="Endpoint", fontName="Arial-Bold", fontSize=7.1,
                          leading=9.2, textColor=NAVY))
styles.add(ParagraphStyle(name="Roles", fontName="Arial", fontSize=7.1,
                          leading=9.2, textColor=TEXT))

def p(text, style="BodyCustom"):
    return Paragraph(text, styles[style])

def page_number(canvas, doc):
    canvas.saveState()
    canvas.setStrokeColor(GRID)
    canvas.line(doc.leftMargin, 1.25 * cm, A4[0] - doc.rightMargin, 1.25 * cm)
    canvas.setFont("Arial", 7.2)
    canvas.setFillColor(colors.HexColor("#64748B"))
    canvas.drawString(doc.leftMargin, 0.78 * cm, "CafeManagementDDD - Endpoint Yetki Matrisi")
    canvas.drawRightString(A4[0] - doc.rightMargin, 0.78 * cm, f"Sayfa {doc.page}")
    canvas.restoreState()

doc = BaseDocTemplate(
    OUTPUT, pagesize=A4,
    rightMargin=1.2 * cm, leftMargin=1.2 * cm,
    topMargin=1.15 * cm, bottomMargin=1.65 * cm,
)
doc.addPageTemplates([__import__("reportlab.platypus", fromlist=["PageTemplate"]).PageTemplate(
    id="main", frames=[Frame(doc.leftMargin, doc.bottomMargin, doc.width, doc.height, id="normal")],
    onPage=page_number
)])

roles = [
    ("Admin", "Sistem, kullanıcı, rol ve tüm operasyonlar"),
    ("Manager", "Kafe operasyonları, çalışan yönetimi ve rapor görüntüleme"),
    ("Waiter", "Masa, rezervasyon ve sipariş yönetimi"),
    ("Cashier", "Ödeme alma ve ödeme/sipariş görüntüleme"),
    ("Kitchen", "Sipariş, sipariş detayı, menü ve stok görüntüleme"),
    ("StockManager", "Ürün, kategori, stok ve reçete yönetimi"),
    ("Accountant", "Gider, ödeme ve satış raporu erişimi"),
]

groups = [
    ("1. Kimlik, Roller ve Kullanıcı Rolleri", [
        ("POST /api/auth/login", "Public", "Giriş işlemi"),
        ("POST /api/auth/register", "Public (ilk Admin); Admin (sonrası)", "Kullanıcı kaydı"),
        ("GET /api/auth/{userId}/roles", "Admin", "Kullanıcının rollerini görüntüleme"),
        ("GET /api/Role/admin-test", "Admin", "Yönetici yetkisi doğrulama"),
        ("GET /api/Role", "Admin", "Rol listesi"),
        ("GET /api/Role/{id}", "Admin", "Rol detayı"),
        ("POST /api/Role", "Admin", "Rol oluşturma"),
        ("PUT /api/Role", "Admin", "Rol güncelleme"),
        ("DELETE /api/Role/{id}", "Admin", "Rol silme"),
        ("GET /api/UserRole", "Admin", "Kullanıcı-rol listesi"),
        ("GET /api/UserRole/{id}", "Admin", "Kullanıcı-rol detayı"),
        ("GET /api/UserRole/user/{userId}", "Admin", "Kullanıcının rol atamaları"),
        ("POST /api/UserRole", "Admin", "Kullanıcıya rol atama"),
        ("DELETE /api/UserRole/{id}", "Admin", "Kullanıcı rolünü kaldırma"),
    ]),
    ("2. Çalışan ve Finans", [
        ("GET /api/Employee", "Admin, Manager", "Çalışan listesi"),
        ("GET /api/Employee/{id}", "Admin, Manager", "Çalışan detayı"),
        ("POST /api/Employee", "Admin, Manager", "Çalışan ekleme"),
        ("PUT /api/Employee/{id}", "Admin, Manager", "Çalışan güncelleme"),
        ("DELETE /api/Employee/{id}", "Admin, Manager", "Çalışan silme"),
        ("GET /api/Expense", "Admin, Accountant, Manager", "Gider listesi"),
        ("GET /api/Expense/{id}", "Admin, Accountant, Manager", "Gider detayı"),
        ("POST /api/Expense", "Admin, Accountant", "Gider ekleme"),
        ("PUT /api/Expense/{id}", "Admin, Accountant", "Gider güncelleme"),
        ("DELETE /api/Expense/{id}", "Admin, Accountant", "Gider silme"),
        ("GET /api/Payments", "Admin, Manager, Cashier, Accountant", "Ödeme listesi"),
        ("GET /api/Payments/table/{tableId}", "Admin, Manager, Cashier, Accountant", "Masa bazlı ödemeler"),
        ("POST /api/Payments", "Admin, Manager, Cashier", "Ödeme alma"),
    ]),
    ("3. Menü, Stok ve Reçeteler", [
        ("GET /api/Product", "Admin, Manager, Waiter, Cashier, Kitchen, StockManager", "Ürün listesi"),
        ("GET /api/Product/{id}", "Admin, Manager, Waiter, Cashier, Kitchen, StockManager", "Ürün detayı"),
        ("POST /api/Product", "Admin, StockManager", "Ürün ekleme"),
        ("DELETE /api/Product/{id}", "Admin, StockManager", "Ürün silme"),
        ("GET /api/ProductCategory", "Admin, Manager, Waiter, Cashier, Kitchen, StockManager", "Kategori listesi"),
        ("GET /api/ProductCategory/{id}", "Admin, Manager, Waiter, Cashier, Kitchen, StockManager", "Kategori detayı"),
        ("POST /api/ProductCategory", "Admin, StockManager", "Kategori ekleme"),
        ("PUT /api/ProductCategory", "Admin, StockManager", "Kategori güncelleme"),
        ("DELETE /api/ProductCategory/{id}", "Admin, StockManager", "Kategori silme"),
        ("GET /api/Stock", "Admin, Manager, Kitchen, StockManager", "Stok listesi"),
        ("GET /api/Stock/{id}", "Admin, Manager, Kitchen, StockManager", "Stok detayı"),
        ("POST /api/Stock", "Admin, StockManager", "Stok ekleme"),
        ("PUT /api/Stock/{id}", "Admin, StockManager", "Stok güncelleme"),
        ("DELETE /api/Stock/{id}", "Admin, StockManager", "Stok silme"),
        ("GET /api/Recipes", "Admin, Manager, Kitchen, StockManager", "Reçete listesi"),
        ("GET /api/Recipes/{id}", "Admin, Manager, Kitchen, StockManager", "Reçete detayı"),
        ("POST /api/Recipes", "Admin, Kitchen, StockManager", "Reçete ekleme"),
        ("PUT /api/Recipes/{id}", "Admin, Kitchen, StockManager", "Reçete güncelleme"),
        ("DELETE /api/Recipes/{id}", "Admin, Kitchen, StockManager", "Reçete silme"),
    ]),
    ("4. Masa, Rezervasyon ve Sipariş", [
        ("GET /api/Table", "Admin, Manager, Waiter, Cashier, Kitchen", "Masa listesi"),
        ("GET /api/Table/{id}", "Admin, Manager, Waiter, Cashier, Kitchen", "Masa detayı"),
        ("POST /api/Table", "Admin, Manager", "Masa ekleme"),
        ("PUT /api/Table/{id}", "Admin, Manager", "Masa güncelleme"),
        ("DELETE /api/Table/{id}", "Admin, Manager", "Masa silme"),
        ("GET /api/Reservation", "Admin, Manager, Waiter, Cashier", "Rezervasyon listesi"),
        ("GET /api/Reservation/{id}", "Admin, Manager, Waiter, Cashier", "Rezervasyon detayı"),
        ("POST /api/Reservation", "Admin, Manager, Waiter", "Rezervasyon oluşturma"),
        ("PUT /api/Reservation/{id}", "Admin, Manager, Waiter", "Rezervasyon güncelleme"),
        ("DELETE /api/Reservation/{id}", "Admin, Manager, Waiter", "Rezervasyon silme"),
        ("GET /api/Order", "Admin, Manager, Waiter, Cashier, Kitchen", "Sipariş listesi"),
        ("GET /api/Order/{id}", "Admin, Manager, Waiter, Cashier, Kitchen", "Sipariş detayı"),
        ("POST /api/Order", "Admin, Manager, Waiter", "Sipariş oluşturma"),
        ("PUT /api/Order", "Admin, Manager, Waiter", "Sipariş güncelleme"),
        ("DELETE /api/Order/{id}", "Admin, Manager, Waiter", "Sipariş silme"),
        ("POST /api/Order/daily-sales-report", "Admin, Manager, Accountant", "Günlük satış raporu"),
        ("GET /api/OrderDetails", "Admin, Manager, Waiter, Cashier, Kitchen", "Sipariş satırları"),
        ("GET /api/OrderDetails/{id}", "Admin, Manager, Waiter, Cashier, Kitchen", "Sipariş satırı detayı"),
        ("POST /api/OrderDetails", "Admin, Manager, Waiter", "Sipariş satırı ekleme"),
        ("PUT /api/OrderDetails", "Admin, Manager, Waiter", "Sipariş satırı güncelleme"),
        ("DELETE /api/OrderDetails/{id}", "Admin, Manager, Waiter", "Sipariş satırı silme"),
    ]),
]

story = [
    p("CafeManagementDDD", "TitleCustom"),
    p("Endpoint Bazlı Yetki Matrisi", "TitleCustom"),
    p("Bu doküman, mevcut REST API uçları için önerilen rol tabanlı erişim yetkilerini içerir. Mevcut durumda yalnızca admin-test endpoint'inde rol kontrolü vardır; listedeki diğer yetkiler uygulama önerisidir.", "Subtitle"),
    p("Rol Tanımları", "H2Custom"),
]

role_data = [[p("Rol", "TableHeader"), p("Kapsam", "TableHeader")]] + [[p(a, "Endpoint"), p(b, "BodyCustom")] for a, b in roles]
role_table = Table(role_data, colWidths=[3.0*cm, 14.6*cm], repeatRows=1)
role_table.setStyle(TableStyle([
    ("BACKGROUND", (0, 0), (-1, 0), NAVY), ("GRID", (0, 0), (-1, -1), 0.35, GRID),
    ("BACKGROUND", (0, 1), (-1, -1), LIGHT), ("VALIGN", (0, 0), (-1, -1), "MIDDLE"),
    ("LEFTPADDING", (0, 0), (-1, -1), 6), ("RIGHTPADDING", (0, 0), (-1, -1), 6),
    ("TOPPADDING", (0, 0), (-1, -1), 5), ("BOTTOMPADDING", (0, 0), (-1, -1), 5),
]))
story += [role_table, Spacer(1, 10), p("Uygulama Notları", "H2Custom"),
          p("Public yalnızca kimlik doğrulama gerektirmeyen erişimi ifade eder. Register endpoint'i, ilk yönetici hesabı oluşturulduktan sonra açık bırakılmamalıdır. Rol adları, veritabanındaki Role.Name değerleriyle birebir eşleşmelidir.", "BodyCustom"),
          PageBreak()]

for index, (title, rows) in enumerate(groups):
    story.append(p(title, "H2Custom"))
    story.append(Spacer(1, 4))
    data = [[p("Endpoint", "TableHeader"), p("Önerilen Roller", "TableHeader"), p("İşlem", "TableHeader")]]
    for endpoint, role_names, action in rows:
        data.append([p(endpoint, "Endpoint"), p(role_names, "Roles"), p(action, "Small")])
    table = Table(data, colWidths=[5.15*cm, 9.15*cm, 3.3*cm], repeatRows=1)
    table.setStyle(TableStyle([
        ("BACKGROUND", (0, 0), (-1, 0), TEAL), ("GRID", (0, 0), (-1, -1), 0.35, GRID),
        ("VALIGN", (0, 0), (-1, -1), "MIDDLE"),
        ("ROWBACKGROUNDS", (0, 1), (-1, -1), [colors.white, MINT]),
        ("LEFTPADDING", (0, 0), (-1, -1), 5), ("RIGHTPADDING", (0, 0), (-1, -1), 5),
        ("TOPPADDING", (0, 0), (-1, -1), 4), ("BOTTOMPADDING", (0, 0), (-1, -1), 4),
    ]))
    story.append(table)
    if index < len(groups) - 1:
        story.append(PageBreak())

doc.build(story)
pdf = pdfium.PdfDocument(OUTPUT)
preview_dir = Path(r"C:\Users\Mustafa\source\repos\CafeManagementDDD\tmp\pdfs\rendered")
preview_dir.mkdir(parents=True, exist_ok=True)
for page_number in range(len(pdf)):
    bitmap = pdf[page_number].render(scale=1.8)
    bitmap.to_pil().save(preview_dir / f"page-{page_number + 1}.png")
print(OUTPUT)
