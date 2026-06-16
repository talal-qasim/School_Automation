# Architectural Decisions & Rationale

Documentation of technical design choices, infrastructure constraints, and non-obvious patterns implemented in the School Automation codebase.

**Canonical schema and migration phases:** [.agents/rules/03-database-architecture.md](../.agents/rules/03-database-architecture.md), [.agents/rules/04-implementation-plan.md](../.agents/rules/04-implementation-plan.md).

---

## 🗃️ 1. Direct ADO.NET Connection Strategy
### Decision
The system utilizes direct, inline instantiation of SQL connections (`SqlConnection` from `Microsoft.Data.SqlClient`) in individual code-behind window controllers, rather than using an external Repository Class layer or Entity Framework Core (EF Core).

### Rationale
- **Development Simplicity**: For a standard desktop workflow, this direct binding reduces architectural boilerplate and allows rapid prototyping of form inputs.
- **Transactional Cleanliness**: Standard `using` blocks provide robust lifecycle management of DB instances, preventing locks or memory leaks on desktop clients.
- **SQL Profiling**: Explicit, parameterized SQL queries allow for highly readable SQL execution that is easily debugged or optimized locally.

---

## 📄 2. Self-Healing Image Lookup for PDF Watermarks
### Decision
The `ExamSchedulePdfGenerator` includes an active, recursive helper method called `FindAnyLogoFile` that climbs up directory chains to find any PNG or JPG containing the term "logo" if the default relative path fails to load.

### Rationale
- **Build Directory Variances**: In WPF application development, execution binaries run out of `/bin/Debug/net10.0-windows/` or similar nested folders, which standard relative path lookups like `"logo.png"` cannot easily trace back to the project root.
- **Asset Resiliency**: If a user renames the logo from `Logo (White background).png` to `Logo__White_background_.png` or standardizes it to `logo.png`, the PDF rendering pipeline resolves the location automatically rather than crashing.

---

## 🎨 3. Memory-Stream Fading of Watermark Opacity
### Decision
WPF rendering threads (`RenderTargetBitmap`, `DrawingVisual`, and `DrawingContext.PushOpacity`) are used dynamically at runtime inside the generator class to convert standard high-contrast images into a 12% transparent watermark.

### Rationale
- **PDFsharp Drawing Boundaries**: Native PDFsharp graphics tools do not support drawing high-resolution transparent watermarks directly from solid source images without writing complex custom byte-level manipulations.
- **Run-Time Performance**: Performing visual scaling and rasterizing in-memory on the native WPF stack is extremely fast and generates a clean PNG bitmap stream that PDFsharp handles natively.

---

## 🔐 4. Local Integrated Windows Security
### Decision
Database authorization uses local integrated security (`Integrated Security=True;TrustServerCertificate=True`) matching:
`Server=LAPTOP-8NP4ITT7;Database=School_Automation;`

### Rationale
- **Simplified Deployment**: Avoids hardcoding plain-text database credentials in client assemblies, delegating authentication security directly to the host OS.
- **LocalDB Scalability**: Perfectly fits a single workstation deployment typically found in smaller educational facilities.

---

## 📚 5. Enrollment-Centric Schema (Target)
### Decision
Academic data (class, fees, attendance, results) moves to `EnrollmentTable` keyed by `AcademicYearTable`. `StudentTable` holds identity only; `ClassID` is dropped after migration.

### Rationale
- Preserves year-over-year history for promotions, fees, and reports.
- Documented in Rule 03/04; API layer deferred until React portal (Phase 2).

---

## 🔐 6. BCrypt Password Hashing
### Decision
Use `BCrypt.Net-Next` for `UserTable.PasswordHash` on admin login and approval flows; migrate legacy plaintext on next successful login.

### Rationale
- Avoids storing new plaintext passwords.
- Keeps old admin accounts usable by verifying plaintext once, then replacing it with a BCrypt hash.

---

## 8. Sections, Registration Numbers, Fee Ledger, Monthly Assessments (Phase 2 delta)
### Decision
- **Sections** are first-class (`SectionTable`); incharge, roll numbers, attendance, results, lesson plans, and section notices are section-scoped.
- **Two identifiers:** permanent `StudentTable.RegistrationNumber` (`QAS-{ClassCode}-{AdmYear}-{Seq4}`) used as the login username, and a yearly per-section `EnrollmentTable.RollNumber`.
- **Fees** use a per-month charge ledger (`FeeLedgerTable`) plus payment rows (`FeePaymentTable`, partial payments allowed) with a running balance. The broken `FeeRecordTable`/`FeeHelper` approach is retired.
- **Results** are generalized to assessments via `ResultTable.AssessmentType` (`First Spell`/`Final Spell`/`Monthly Test`) + `MonthName`; monthly tests are separate from spells.
- **Promotion** moves to next-year bulk promotion (deselect held-back; struck-off retained in history).

### Rationale
- Matches the QAS plan: multi-section classes, partial fee collection, year-over-year history, monthly assessments, and a permanent student identity that survives promotion.
- Supersedes the earlier same-year promotion note (#7) for the QAS rollout.

---

## 7. Same-Year Promotion Handling (superseded by #8 for QAS rollout)
### Decision
`StudentPromotion` records a row in `PromotionTable` and updates the existing active `EnrollmentTable.ClassID` to the next class for the active academic year.

### Rationale
- `EnrollmentTable` has a unique `(StudentID, AcademicYearID)` constraint, so creating a second enrollment in the same year fails.
- The promotion history is preserved in `PromotionTable`, while the active enrollment remains the single source for the student's current class.
