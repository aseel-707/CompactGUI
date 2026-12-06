> **ملاحظة:** هذا المستودع هو نسخة معدّلة (Fork) مبنية على المشروع الأصلي [IridiumIO/CompactGUI](https://github.com/IridiumIO/CompactGUI)، مع إضافات وتحسينات تشمل: الدعم الكامل للغة العربية (`ar-SA`)، عداد نسبة مئوية (`0%` → `100%`)، إحصائيات مباشرة للوقت المنقضي والمتبقي وعدد الملفات، تسريع عملية الضغط، وإصلاحات أمان واستقرار.

<p align="center"><img src="https://github.com/IridiumIO/CompactGUI/assets/1491536/64f66b5d-0710-4f66-8b88-6a69f7eb9b63" width="500"></p>

<p align="center">
  <a href="https://github.com/IridiumIO/CompactGUI/releases">
    <img alt="GitHub Downloads (all assets, all releases)" src="https://img.shields.io/github/downloads/IridiumIO/CompactGUI/total?style=for-the-badge&logo=github"></a>&nbsp;&nbsp;&nbsp;&nbsp;
  <a href="https://github.com/IridiumIO/CompactGUI/releases">
    <img alt="GitHub Release" src="https://img.shields.io/github/v/release/IridiumIO/CompactGUI?style=for-the-badge"></a>
  </br>
</p>

<p align="center"><b>يقوم CompactGUI بضغط ألعابك وبرامجك بشفافية مما يقلل المساحة التي تستخدمها دون التأثير على أدائها أو عملها. يعمل مباشرةً مع واجهة Win32 API لتحقيق نفس نتيجة أداة سطر الأوامر <code>compact.exe</code> المدمجة في ويندوز 10 وما بعده.</b></p>

&nbsp;

<p align="center"><img src="../CompactGUI/assets/Home.png" width="750"/></p>
<p align="center">
<img src="../CompactGUI/assets/Compression.png" width="250"/>
<img src="../CompactGUI/assets/Database.png" width="250"/>
<img src="../CompactGUI/assets/Watcher.png" width="250"/>
</p>

---

**كيف يعمل؟**

CompactGUI هو واجهة سهلة الاستخدام تستفيد من خوارزميات ضغط نظام الملفات المدمجة في برنامج تشغيل Windows Overlay Filter (WOF)، والتي قُدّمت لأول مرة في ويندوز 10. يتيح ضغط أي ملفات أو مجلدات (مع التركيز على الألعاب) بشكل شفاف، دون فقدان في الأداء ومع توفير كبير في مساحة القرص.

**بشكل شفاف؟ ماذا يعني ذلك؟**

الضغط الشفاف يعني أنه يمكنك الاستمرار في استخدام الملفات والألعاب والبرامج بشكل طبيعي تماماً كما اعتدت دون الحاجة لفك الضغط يدوياً مثل ملفات Zip أو Rar، مع استهلاك مساحة أقل على القرص.

## التثبيت

يمكنك تنزيل أحدث إصدار من صفحة [Releases](https://github.com/IridiumIO/CompactGUI/releases) أو التثبيت عبر Winget:

```powershell
winget install CompactGUI
```

## الاستخدامات

- تقليل حجم الألعاب (مثل ARK: Survival Evolved من 169 GB إلى 91.2 GB).
- تقليل حجم البرامج (مثل Adobe Photoshop من 1.71 GB إلى 886 MB).
- ضغط أي مجلد آخر على جهازك.

## المزايا الإضافية

- عرض مرئي لتقدم الضغط وإحصائيات التوفير.
- قائمة قابلة للتخصيص لأنواع الملفات ضعيفة الانضغاط لتخطيها لكل مجلد.
- تقدير نسبة الضغط استناداً إلى قاعدة بيانات مجتمعية لألعاب Steam، وتقدير ذكي للمجلدات الأخرى.
- التكامل مع قائمة النقر بزر الفأرة الأيمن في مستكشف ويندوز.
- مراقب الخلفية (Background Watcher) لمراقبة المجلدات المضغوطة وإعادة ضغطها تلقائياً عند التحديث.

## تنبيه مهم

**لا يُنصح باستخدام هذه الأداة على الألعاب التي تستخدم تقنية DirectStorage في ويندوز 11.**

تقنية DirectStorage تسمح للألعاب بتحميل الأصول مباشرة من SSD إلى كرت الشاشة متجاوزةً المعالج، وضغط هذه الملفات سيجبر النظام على فك ضغطها عبر المعالج مما يلغي فائدة التقنية.
