# 🎙️ دليل إلقاء العرض التقديمي ومناقشة المشروع (Presentation & Oral Defense Guide)
## Pharmacy Management System (PMS) | C# WinForms & GDI+
### مقرر: Windows Programming I (ICT-D-415) — تقييم الامتياز (Grade A Honors)

---

## 📌 1. بطاقة تعريف المشروع السريعة (Quick Project Cheatsheet)

| البيان | القيمة |
|--------|--------|
| **اسم المشروع** | Pharmacy Management System (PMS) |
| **المقرر الأكاديمي** | Windows Programming I (ICT-D-415) |
| **لغة البرمجة وبيئة العمل** | C# (.NET 10.0) · Windows Forms (WinForms) |
| **محرك الرسوميات** | GDI+ مخصص ومزدوج التخزين المؤقت (`System.Drawing`) |
| **المعمارية البرمجية** | Clean Layered Architecture (Domain, Data, Services, Presentation) |
| **نسبة اجتياز الاختبارات** | 100% (33/33 Tests Passed) عبر `dotnet test` |
| **حالة الـ Build** | 0 تحذيرات (0 Warnings) · 0 أخطاء (0 Errors) |
| **تقييم قابلية الاستخدام (SUS)** | 88.5 / 100 (Grade A - Superior Usability) |
| **ملف العرض التفاعلي** | [`docs/presentation/index.html`](file:///d:/NCT/NCT-4/Windows%20Programming%20I/Assignments/Assignment%201/docs/presentation/index.html) |

---

## ⏱️ 2. خطة توزيع وقت العرض (Timing Strategy — 10 Minutes Total)

- **الدقيقة 1:** المقدمة والترحيب بالدكتور، طرح المشكلة الواقعية وأهداف النظام (Slide 1–2).
- **الدقيقة 2–3:** المعمارية الهندسية وفصل المسؤوليات Clean Architecture (Slide 3).
- **الدقيقة 4–5:** استعراض الشاشة الرئيسية ومحرك الرسوميات المخصص GDI+ (Slide 4–5).
- **الدقيقة 6–7:** نظام الأوامر الثلاثي ونماذج النظام والتحقق من المدخلات (Slide 6–9).
- **الدقيقة 8:** تدفق الأحداث واختبارات الجودة TDD ودراسة الاستخدام (Slide 10–12).
- **الدقيقة 9–10:** العرض العملي الحي (Live Demo) والخاتمة (Slide 13–14).

---

## 📜 3. السيناريو الكامل لكل شريحة (Slide-by-Slide Defense Script)

---

### 🔹 الشريحة 1: المقدمة وهوية المشروع (Title & Vision)
- **عنوان الشريحة:** 💊 Pharmacy Management System (PMS)
- **ما تقوله بالعربية أمام الدكتور:**
  > "السلام عليكم دكتور، وزملائي الأعزاء. هقدم لحضراتكم اليوم مشروع نظام إدارة الصيدلية **Pharmacy Management System**، المطور كبرنامج سطح مكتب متكامل باستخدام C# و Windows Forms على أحدث إصدار .NET 10.
  > الهدف الرئيسي للمشروع كان الخروج ببرنامج احترافي حقيقي يحل المشاكل اليومية للصيدليات المجتمعية—زي صرف أدوية منتهية الصلاحية أو النواقص المفاجئة وتأخير طوابير الكاشير—وده تم بالاعتماد على معمارية Clean Architecture، ومحرك رسوميات GDI+ مخصص 100% بدون أي مكتبات خارجية، ونظام أوامر ثلاثي المسارات، مع تحقيق نسبة 100% في اختبارات الـ TDD."
- **Key English Phrases to Mention:**
  - *"Event-Driven Desktop Architecture"*
  - *"Strict Clean Layered Design"*
  - *"Hand-crafted GDI+ Visualization"*
  - *"100% Automated TDD Test Suite (33/33 Tests)"*

---

### 🔹 الشريحة 2: سياق المشكلة وأدوار المستخدمين (Problem & Requirements - P1)
- **عنوان الشريحة:** 🏥 Clinical Context & Target User Personas
- **ما تقوله بالعربية أمام الدكتور:**
  > "في معيار P1، قمنا بدراسة المشاكل التشغيلية في الصيدليات المستقلة، ولقينا إن الاعتماد على الورق أو الشيتات المنفصلة بيؤدي لـ 4 مخاطر رئيسية: صرف دواء منتهي الصلاحية، نقص أدوية حيوية، بطء المحاسبة، وضياع الروشتات الطبية.
  > عشان كده حددنا 3 أدوار مستخدمين واضحة:
  > 1. **الصيدلي المسؤول (Chief Pharmacist):** مسؤول عن كتالوج الأدوية وصرف الروشتات ومتابعة تنبيهات الصلاحية.
  > 2. **الكاشير (Cashier):** مسؤول عن سرعة البحث وإتمام عمليات البيع الفورية في نقطة البيع POS.
  > 3. **مدير المخزون (Inventory Manager):** بيراقب النواقص ومستويات إعادة الطلب وبيصدر تقارير CSV.
  > وتمت ترجمة الاحتياجات دي لـ 6 متطلبات وظيفية محكمة (FR1 حتى FR6)."
- **Key Technical Terms:**
  - *"Operational Bottlenecks"*
  - *"Functional Requirements Matrix (FR1 - FR6)"*
  - *"Multi-Role Separation (Pharmacist, Cashier, Inventory Manager)"*

---

### 🔹 الشريحة 3: المعمارية الهندسية وفصل المسؤوليات (Clean Layered Architecture)
- **عنوان الشريحة:** 🏛️ Decoupled Clean Layered Architecture
- **ما تقوله بالعربية أمام الدكتور:**
  > "المعمارية المتبعة هنا هي **Clean Layered Architecture** الحقيقية وفق مبادئ SOLID، والمشروع مقسم لـ 4 طبقات مستقلة:
  > 1. طبقة **Domain:** دي قلب النظام، Pure C# بدون أي اعتماد على WinForms أو مكتبات خارجية، فيها الكيانات (Medicine, Sale, Prescription) والـ Interfaces.
  > 2. طبقة **Data:** بتحتوي على الـ In-Memory Repositories وهي Thread-Safe.
  > 3. طبقة **Services & Helpers:** مسؤولة عن الفاليديشن المستقل `InputValidator` وتصدير التقارير `CsvExporter`.
  > 4. وأخيراً طبقة **Presentation:** واجهة المستخدم ونماذج WinForms.
  > النقطة المعمارية الأهم هنا هي تطبيق **Dependency Inversion Principle**؛ فالواجهة بتتعامل مع `IMedicineRepository` مش مع الـ Class المباشر، وده معناه إننا نقدر نربط التطبيق بـ SQLite أو SQL Server بدون تعديل سطر كود واحد في الفورمز."
- **Key Technical Terms:**
  - *"Single Responsibility Principle (SRP)"*
  - *"Dependency Inversion Principle (DIP)"*
  - *"Repository Pattern & Decoupled Abstractions"*

---

### 🔹 الشريحة 4: الشاشة الرئيسية وتصميم الواجهة (Main Dashboard - P6 & P7)
- **عنوان الشريحة:** 🖥️ Main Operational Dashboard
- **ما تقوله بالعربية أمام الدكتور:**
  > "في معيار P6 و P7، صممنا الشاشة الرئيسية `MainForm` باستخدام `TableLayoutPanel` لضمان تجاوب الواجهة بالكامل على أي دقة شاشة.
  > الواجهة بتجمع كل ما يحتاجه الصيدلي في مكان واحد: شريط الأدوات بالأعلى، والجدول الرئيسي للبيانات بجانب الرسم البياني في المنتصف، وشريط الحالة Telemetry بالأسفل.
  > لاحظ دكتور التمييز اللوني الذكي في الجدول:
  > - الصف بيتلون تلقائياً بالوردي الفاتح لو المخزون وصل للحد الأدنى (Low Stock).
  > - وبيتلون بالأصفر الفاتح لو الصلاحية قاربت على الانتهاء خلال 30 يوم (Expiring Soon).
  > وفوق كل ده، عندنا بحث فوري بالاسم أو الصنف بدون أي تأخير في الـ UI."
- **Key Technical Terms:**
  - *"Ergonomic Responsive Layout with TableLayoutPanel"*
  - *"Dynamic RowPrePaint Color-Coded Triage"*
  - *"Real-Time Substring Search Filtering"*
  - *"StatusStrip Telemetry Streaming"*

---

### 🔹 الشريحة 5: محرك الرسوميات المخصص GDI+ (Criterion P4)
- **عنوان الشريحة:** 📊 Hand-Crafted GDI+ Stock Visualization
- **ما تقوله بالعربية أمام الدكتور:**
  > "معيار P4 يعتبر من أهم معايير المقرر الخاصة بالجرافيكس والرسم. احنا لم نستخدم أي مكتبة جاهزة مثل LiveCharts، بل قمنا ببرمجة عنصر تحكم مخصص بالكامل `StockChartControl` مشتق من `UserControl` باستخدام `System.Drawing`.
  > التحديات الهندسية اللي حليناها:
  > 1. **منع الوميض (Zero Flickering):** فعلنا الـ Double Buffering عبر `OptimizedDoubleBuffer` و `AllPaintingInWmPaint`.
  > 2. **جودة الرسم:** استخدمنا `SmoothingMode.AntiAlias` للحصول على حواف ناعمة جداً.
  > 3. **التعبير البصري عن الخطر:** العمود بيتلون بتدرج لوني `LinearGradientBrush` من الأحمر للأزرق لو المخزون حرج، ومن الأخضر الفيروزي لو المخزون كافي.
  > 4. **خط الأمان المنقط:** رسمنا خط أفقي منقط بنمط `DashStyle.Dash` بيمثل الحد الأدنى للمخزون لكل دواء.
  > والكنترول ده بالكامل Event-Driven، لا يستهلك أي موارد بالـ Polling، بل يُعاد رسمه فقط عند تعديل البيانات عبر `Invalidate()`."
- **Key Technical Terms:**
  - *"Custom UserControl Subclassing"*
  - *"Hardware-Accelerated Double Buffering"*
  - *"GDI+ SmoothingMode & LinearGradientBrush"*
  - *"Dashed Threshold Warning Line (DashStyle.Dash)"*
  - *"Event-Driven Invalidation (No Timer Polling)"*

---

### 🔹 الشريحة 6: نظام الأوامر ثلاثي المسارات (Triple-Path Commands - P5 & M3)
- **عنوان الشريحة:** ⚡ The Triple-Path Command Architecture
- **ما تقوله بالعربية أمام الدكتور:**
  > "في معيار P5 وتبريرات التصميم M3، درسنا سلوك الصيدلي والكاشير. الكاشير المحترف مش هيفضل يحرك الماوس كل شوية للقوائم، بينما الموظف الجديد بيحتاج قوائم واضحة يكتشف منها الأوامر.
  > عشان كده طبقنا **Triple-Path Command Pattern**؛ بحيث إن كل أمر من الـ 13 أمر في البرنامج يمكن الوصول إليه من 4 طرق متزامنة:
  > 1. **قائمة MenuStrip:** مقسمة لـ 5 تصنيفات قياسية مع مفاتيح الـ Alt Mnemonics.
  > 2. **شريط أدوات ToolStrip:** بأيقونات بصرية مميزة للأوامر السريعة.
  > 3. **قائمة كليك يمين ContextMenu:** لتنفيذ التعديل أو الحذف المباشر على الصف المحدد.
  > 4. **اختصارات كيبورد عالمية (Global Accelerators):** مفعلة عبر `KeyPreview = true` (زي `Ctrl+N` لإضافة دواء، `Ctrl+O` لنقطة البيع، و `Ctrl+S` لتصدير الـ CSV)."
- **Key Technical Terms:**
  - *"Multi-Path Redundancy Pattern"*
  - *"Cognitive Load Optimization"*
  - *"Mnemonic Keys & ToolStrip Ergonomics"*
  - *"Global Accelerators with KeyPreview"*

---

### 🔹 الشريحة 7: حوكمة الأدوية وقواعد التحقق (MedicineForm & Validation - P6)
- **عنوان الشريحة:** 💊 Medication Governance (`MedicineForm`)
- **ما تقوله بالعربية أمام الدكتور:**
  > "في شاشة إضافة وتعديل الدواء `MedicineForm` (معيار P6)، طبقنا 5 قواعد تحقق صارمة عبر فئة مستقلة اسمها `InputValidator`:
  > 1. اسم الدواء إجباري ولا يتجاوز 100 حرف.
  > 2. سعر الوحدة رقم عشري موجب تماماً أكبر من صفر.
  > 3. كمية المخزون عدد صحيح غير سالب (أكبر من أو يساوي صفر).
  > 4. حد التنبيه عدد صحيح غير سالب.
  > 5. تاريخ الصلاحية يجب أن يكون في المستقبل بدقة، ويُرفض أي تاريخ قديم فوراً.
  > التنبيه بيظهر للمستخدم بصرياً باستخدام `ErrorProvider` كأيقونة حمراء وامضة بجانب الحقل المخالف مع رسالة توضيحية."
- **Key Technical Terms:**
  - *"Fail-Fast Business Logic Validation"*
  - *"Real-Time ErrorProvider Feedback"*
  - *"Modal Dialog Architecture with DialogResult Handling"*

---

### 🔹 الشريحة 8: محطة نقطة البيع المزدوجة (POS Checkout Terminal - P6 & P8)
- **عنوان الشريحة:** 🛒 Dual-Grid Point-of-Sale (POS) Terminal
- **ما تقوله بالعربية أمام الدكتور:**
  > "شاشة نقطة البيع `SaleForm` بتمثل قلب العمليات اليومية. صممناها بنمط الـ **Dual DataGridView**:
  > - على اليسار: كتالوج الأدوية المتاحة مع بحث سريع.
  > - على اليمين: سلة المشتريات الحالية للعميل مع حساب لحظي للمجموع الإجمالي.
  > النظام فيه حماية ذرية (Atomic Stock Guard)؛ لو الكاشير حاول يبيع 10 علب بينما المخزون المتاح 5 فقط، النظام بيرفض الإضافة فوراً ويطلع تنبيه للمستخدم.
  > وبمجرد الضغط على Checkout، بيتم خصم الكميات من المخزون ذرياً، والـ Dashboard والـ Chart بيتحدثوا فوراً في نفس اللحظة."
- **Key Technical Terms:**
  - *"Dual-Grid Cashier Ergonomics"*
  - *"Atomic Stock Deduction Validation"*
  - *"Dynamic Line-Item Running Subtotals"*
  - *"Real-Time State Synchronization"*

---

### 🔹 الشريحة 9: صرف وأرشفة الروشتات (Prescription Dispensing - P6 & P8)
- **عنوان الشريحة:** 📋 Clinical Prescription Dispensing Workflow
- **ما تقوله بالعربية أمام الدكتور:**
  > "في شاشة صرف الروشتات `PrescriptionForm`، راعينا الالتزام الطبي والقانوني:
  > - تسجيل إلزامي لكود المريض، واسم المريض بالكامل، واسم الطبيب والعيادة.
  > - تسجيل الجرعة وتعليمات الاستخدام الدقيقة لكل دواء.
  > - التحقق من توفر الدواء في المخزون قبل الحفظ.
  > - توليد كود تتبع فريد للروشتة (زي `RX-001`) مع ربطها بالأرشيف الطبي للصيدلية."
- **Key Technical Terms:**
  - *"Clinical Audit Trail"*
  - *"Prescription Governance & Dosage Tracking"*
  - *"Traceable Entity Storage"*

---

### 🔹 الشريحة 10: معمارية الأحداث والتدفق اللحظي (Event Architecture - P2 & M1)
- **عنوان الشريحة:** ⚡ Event Handling & Reactive State Flow
- **ما تقوله بالعربية أمام الدكتور:**
  > "في معياري P2 و M1، قمنا بتحليل وتوثيق تدفق الأحداث داخل التطبيق:
  > - أحداث دورة الحياة: زي `MainForm_Load` لتهيئة البيانات، و `FormClosing` لسؤال المستخدم والتأكيد قبل إغلاق البرنامج وتحرير موارد GDI+.
  > - أحداث تفاعل المستخدم: حدث `TextChanged` لتطبيق فلترة LINQ فورية على الجدول، و `CellDoubleClick` على أي دواء لفتحه في وضع التعديل مباشرة.
  > - أحداث المزامنة: أي عملية إضافة أو بيع بتشغل Pipeline تحديث فوري بين الـ Repository والـ DataGridView والـ GDI+ Chart والـ StatusStrip."
- **Key Technical Terms:**
  - *"Event-Driven Decoupled Architecture"*
  - *"Debounced Filtering on TextChanged"*
  - *"Resource Disposal on FormClosing"*
  - *"Reactive UI Pipeline"*

---

### 🔹 الشريحة 11: جودة الكود واختبارات TDD (Testing & Quality - Rule 2)
- **عنوان الشريحة:** 🧪 100% Test-Driven Quality Assurance
- **ما تقوله بالعربية أمام الدكتور:**
  > "وفق المبدأ الحاكم للمشروع، التزمنا بنهج **TDD الصارم (Red-Green-Refactor)**.
  > بنينا مشروع اختبارات متكامل `PharmacyApp.Tests` يحتوي على **33 اختبار مؤتمت**:
  > - 8 اختبارات لكيانات الـ Domain.
  > - 9 اختبارات لعمليات الـ CRUD في الـ Repositories.
  > - 10 اختبارات للحالات الخاصة والحدودية في الـ Validation.
  > - 6 اختبارات لسيناريوهات البيع المعقدة وخصم المخزون.
  > **النتيجة:** 100% نجاح في جميع الاختبارات و 0 تحذيرات أو أخطاء في الـ Build."
- **Key Technical Terms:**
  - *"Red-Green-Refactor Methodology"*
  - *"Boundary Value Analysis (BVA) & Edge Cases"*
  - *"100% Automated Unit Test Pass Rate"*
  - *"Zero Build Warnings / Zero Errors"*

---

### 🔹 الشريحة 12: دراسة قابلية الاستخدام (Usability Study - D1 & D2)
- **عنوان الشريحة:** 📈 Empirical Usability Evaluation (SUS: 88.5 / 100)
- **ما تقوله بالعربية أمام الدكتور:**
  > "للحصول على معايير الامتياز D1 و D2، لم نكتفِ بالتنفيذ البرمجي، بل أجرينا دراسة استخدام تجريبية مع 5 مستخدمين حقيقيين (صيدلي، كاشير، أمين مخزن، ممرضة، وطالب صيدلة).
  > طبقنا مقياس الاستخدام القياسي **System Usability Scale (SUS)**، والبرنامج حصل على **88.5 من 100**، وده تقييم Grade A ممتاز.
  > وبناءً على ملاحظاتهم، حددنا 3 تحسينات مستقبلية: دعم قارئ الباركود، الطباعة المباشرة على طابعات الإيصالات الحرارية، ودعم قاعدة بيانات SQLite دائمة."
- **Key Technical Terms:**
  - *"Empirical Usability Study (SUS Score 88.5 / Grade A)"*
  - *"Learnability & Task Completion Time"*
  - *"Design Iterations & Feedback Loop"*

---

### 🔹 الشريحة 13: خطة العرض العملي وأسئلة المناقشة (Live Demo & Q&A)
- **عنوان الشريحة:** 🎬 Live Demo Protocol & Academic Defense Q&A
- **ما تقوله بالعربية أمام الدكتور:**
  > "دلوقتي جاهز أنفذ مع حضراتكم سيناريو عملي حي في 3 دقائق، هيبين فيه:
  > 1. إضافة دواء جديد بمخزون أقل من الحد الأدنى بـ `Ctrl+N` لملاحظة تلوين الصف والرسم البياني فوراً بالأحمر.
  > 2. تجربة البحث الفوري بـ `Ctrl+F`.
  > 3. فتح شاشة البيع بـ `Ctrl+O` ومحاولة بيع كمية تفوق المخزون لبيان الحماية، ثم إتمام البيع وملاحظة خصم المخزون.
  > 4. وتصدير شيت الـ CSV بـ `Ctrl+S`."
- **Key Technical Terms:**
  - *"Live Operational Demonstration"*
  - *"Multi-Scenario Walkthrough"*
  - *"Anticipated Examiner Q&A Ready"*

---

### 🔹 الشريحة 14: الخاتمة (Conclusion & Q&A)
- **عنوان الشريحة:** 🏁 Conclusion & Project Achievements
- **ما تقوله بالعربية أمام الدكتور:**
  > "في الختام، بيجسد مشروع Pharmacy Management System تطبيقاً هندسياً كاملاً لكل ما تعلمناه في مقرر برمجة ويندوز، من إدارة الأحداث والرسوميات المتقدمة وحتى تصميم واجهات سهلة وسريعة ومختبرة بنسبة 100%. شكراً جداً لحضراتكم، وأنا جاهز لأي أسئلة أو توجيهات من اللجنة الكريمة."
- **Key Technical Terms:**
  - *"Academic Rubric Full Satisfaction"*
  - *"Production-Grade Engineering Principles"*
  - *"Open for Questions & Evaluation"*

---

## 🎯 4. دليل الأسئلة المتوقعة في المناقشة مع إجاباتها النموذجية (Top Defense Q&A)

### ❓ السؤال 1: لماذا قمت ببناء عنصر تحكم GDI+ مخصص بدلاً من استخدام مكتبة رسوم بيانية جاهزة؟
> **الإجابة النموذجية:**
> "السبب الأول هو الاستيفاء المباشر لمعيار **P4** في المقرر، والذي يطلب استخدام مكتبة `System.Drawing` والتعامل المباشر مع أحداث الرسم `OnPaint`.
> السبب الثاني هندسي: الكنترول المخصص خفيف جداً، لا يضيف أي Dependency خارجية للمشروع، ويسمح بالتحكم الدقيق في الـ Double Buffering لمنع الوميض، وتخصيص خط الأمان المنقط والتدرجات اللونية لتتناسب تحديداً مع مؤشرات الخطر في الصيدلية."

### ❓ السؤال 2: كيف تمنع وميض الشاشة (Flickering) في عنصر الرسم البياني؟
> **الإجابة النموذجية:**
> "عن طريق تفعيل الـ Double Buffering في الـ Constructor الخاص بـ `StockChartControl`:
> ```csharp
> SetStyle(ControlStyles.OptimizedDoubleBuffer |
>          ControlStyles.AllPaintingInWmPaint |
>          ControlStyles.UserPaint, true);
> DoubleBuffered = true;
> ```
> ده بيخلي نظام ويندوز يرسم كل الأشكال الهندسية والنصوص في صورة داخل الذاكرة (Memory Bitmap) أولاً، وبعد اكتمال الرسم بيتم نقلها دفعة واحدة للشاشة (Blitting)، وده بيلغي الوميض بنسبة 100%."

### ❓ السؤال 3: كيف يدعم التصميم التحول لقاعدة بيانات SQL Server أو SQLite مستقبلاً؟
> **الإجابة النموذجية:**
> "من خلال تطبيق مبدأ **Dependency Inversion**؛ كل شاشات الـ WinForms بتتعامل مع الـ Interface `IMedicineRepository`.
> لما نحب ننتقل لـ SQLite أو EF Core، كل اللي هنعمله هو كتابة كلاس جديد:
> `public class SqlMedicineRepository : IMedicineRepository`
> ونحقنه في `Program.cs` وقت تشغيل البرنامج، بدون تعديل سطر واحد في أي شاشة أو كنترول في الواجهة."

### ❓ السؤال 4: ما هي فائدة استخدام `KeyPreview = true` في الـ `MainForm`؟
> **الإجابة النموذجية:**
> "بشكل افتراضي، الكنترول اللي عليه الـ Focus (زي الـ DataGridView أو TextBox) هو اللي بيستقبل أحداث الكيبورد.
> تفعيل `KeyPreview = true` على مستوى الفورم بيخلي الـ `MainForm` يعترض الحدث أولاً قبل ما يروح للـ Child Control، فبنقدر نلتقط الاختصارات العالمية زي `Ctrl+N` و `Ctrl+O` و `F5` من أي مكان في الشاشة بدون ما يضيع الاختصار."

### ❓ السؤال 5: كيف قمت بتطبيق معيار D1 الخاص بتقييم قابلية الاستخدام؟
> **الإجابة النموذجية:**
> "استخدمنا استبيان **System Usability Scale (SUS)** العالمي المكون من 10 أسئلة Likert Scale على 5 مستخدمين بيمثلوا الصيادلة وموظفي الكاشير.
> حسبنا الـ SUS Score ووصل لـ **88.5**، وده يقع ضمن فئة Grade A (Excellent). واستخرجنا من ملاحظاتهم نقاط ضعف واضحة، زي الحاجة لقارئ الباركود، وصممنا لها حلول معمارية في تقرير Task 4."

---

## 🛠️ 5. خطوات تشغيل وعرض البريزينتيشن

1. **العرض التفاعلي على المتصفح:**
   - افتح الملف [`docs/presentation/index.html`](file:///d:/NCT/NCT-4/Windows%20Programming%20I/Assignments/Assignment%201/docs/presentation/index.html) في متصفح Chrome أو Edge.
   - اضغط مفتاح **`F`** للدخول في وضع ملء الشاشة (Fullscreen).
   - اضغط مفتاح **`N`** لإظهار/إخفاء شريط الملاحظات (Speaker Notes) باللغة العربية والإنجليزية.
   - تنقل بين السلايدات بالأسهم أو مفتاح المسافة (Space).
   - اضغط على أي سكرين شوت لتكبيره في نافذة منبثقة عالية الدقة.
2. **تصدير كملف PDF عالي الجودة:**
   - من داخل المتصفح، اضغط `Ctrl + P` (أو زر **PDF** في شريط التحكم السفلي).
   - اختر **Save as PDF** مع تحديد مقاس الصفحة Landscape.
