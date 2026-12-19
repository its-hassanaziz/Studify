using Microsoft.EntityFrameworkCore;
using Studify.Models;

namespace Studify.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Scholarship> Scholarships => Set<Scholarship>();
    public DbSet<ScholarshipBookmark> ScholarshipBookmarks => Set<ScholarshipBookmark>();
    public DbSet<ScholarshipSubscription> ScholarshipSubscriptions => Set<ScholarshipSubscription>();
    public DbSet<ScholarshipAlertPreference> ScholarshipAlertPreferences => Set<ScholarshipAlertPreference>();
    public DbSet<ScholarshipUpdate> ScholarshipUpdates => Set<ScholarshipUpdate>();
    public DbSet<EmailNotification> EmailNotifications => Set<EmailNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.FirebaseUid).IsUnique().HasFilter("[FirebaseUid] IS NOT NULL");
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.Property(u => u.FirebaseUid).HasMaxLength(128);
            entity.Property(u => u.AuthProvider).IsRequired().HasMaxLength(32);
            entity.Property(u => u.Role).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Scholarship>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Title).IsRequired().HasMaxLength(250);
            entity.Property(s => s.UniversityName).IsRequired().HasMaxLength(200);
            entity.Property(s => s.Country).IsRequired().HasMaxLength(100);
            entity.Property(s => s.DegreeLevel).IsRequired().HasMaxLength(50);
            entity.Property(s => s.FieldOfStudy).IsRequired().HasMaxLength(150);
            entity.Property(s => s.ScholarshipType).IsRequired().HasMaxLength(50);
            entity.Property(s => s.LanguageProficiencyRequirement).IsRequired().HasMaxLength(100);
            entity.Property(s => s.OfficialLink).IsRequired().HasMaxLength(500);

            entity.HasIndex(s => s.Country);
            entity.HasIndex(s => s.DegreeLevel);
            entity.HasIndex(s => s.FieldOfStudy);
            entity.HasIndex(s => s.ScholarshipType);
            entity.HasIndex(s => s.Deadline);
            entity.HasIndex(s => s.IsActive);
        });

        modelBuilder.Entity<ScholarshipBookmark>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.HasIndex(b => new { b.UserId, b.ScholarshipId }).IsUnique();

            entity.HasOne(b => b.User)
                .WithMany(u => u.Bookmarks)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Scholarship)
                .WithMany(s => s.Bookmarks)
                .HasForeignKey(b => b.ScholarshipId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ScholarshipSubscription>(entity =>
        {
            entity.HasKey(sub => sub.Id);
            entity.HasIndex(sub => new { sub.UserId, sub.ScholarshipId }).IsUnique();

            entity.HasOne(sub => sub.User)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(sub => sub.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sub => sub.Scholarship)
                .WithMany(s => s.Subscriptions)
                .HasForeignKey(sub => sub.ScholarshipId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ScholarshipAlertPreference>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.HasOne(p => p.User)
                .WithMany(u => u.AlertPreferences)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ScholarshipUpdate>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.HasOne(u => u.Scholarship)
                .WithMany(s => s.Updates)
                .HasForeignKey(u => u.ScholarshipId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EmailNotification>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.HasIndex(n => n.DedupKey);
            entity.HasIndex(n => new { n.UserId, n.CreatedAt });

            entity.HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(n => n.Scholarship)
                .WithMany()
                .HasForeignKey(n => n.ScholarshipId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        SeedCatalogScholarships(modelBuilder);
    }

    private static void SeedCatalogScholarships(ModelBuilder modelBuilder)
    {
        var baseDate = new DateTime(2026, 12, 14, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Scholarship>().HasData(
            new Scholarship
            {
                Id = 1,
                Title = "Fulbright Foreign Student Program 2027-2028",
                Description = "The Fulbright Foreign Student Program enables graduate students, young professionals, and artists from abroad to study and conduct research in the United States.",
                UniversityName = "Selected US Universities via IIE",
                Country = "United States",
                City = "Washington D.C.",
                DegreeLevel = "Master's",
                FieldOfStudy = "Computer Science & IT",
                ScholarshipType = "Fully Funded",
                LanguageProficiencyRequirement = "TOEFL iBT 100 or IELTS 7.5",
                EligibleDegreePrograms = "MSc Computer Science, Data Science, Artificial Intelligence, Cybersecurity, Software Engineering",
                CoverageDetails = "Full tuition fee waiver; Monthly living stipend ($1800-$2500/month); Round-trip international airfare; Comprehensive health insurance; Academic book and settling-in allowance",
                EligibilityCriteria = "Minimum 16 years of education (4-year Bachelor's degree); Strong academic standing (minimum 3.0 CGPA out of 4.0); Commitment to returning to home country after completion",
                RequiredDocuments = "Academic transcripts; 3 letters of reference; Statement of purpose; Study and research objectives essay; Valid passport",
                OfficialLink = "https://foreign.fulbrightonline.org",
                Deadline = new DateTime(2027, 10, 15, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 8, 15, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0)",
                NumberOfAwards = 4000,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 2,
                Title = "DAAD Helmut-Schmidt-Programme (Master's in Public Policy)",
                Description = "The DAAD Helmut-Schmidt-Programme offers future leaders from developing countries the opportunity to obtain a Master's degree in disciplines relevant to social, political, and economic development.",
                UniversityName = "Consortium of German Universities (Hertie School, University of Passau)",
                Country = "Germany",
                City = "Berlin",
                DegreeLevel = "Master's",
                FieldOfStudy = "Social Sciences & Humanities",
                ScholarshipType = "Fully Funded",
                LanguageProficiencyRequirement = "IELTS 6.5 or TOEFL iBT 80",
                EligibleDegreePrograms = "Master of Public Policy, Development Studies, International Relations, Public Governance",
                CoverageDetails = "Full tuition fee exemption; Monthly scholarship stipend of EUR 934; Health insurance coverage; Travel allowance; 6-month preparatory German language course",
                EligibilityCriteria = "Bachelor's degree with above-average academic results (upper third); Graduation within the last 6 years; Demonstrated civic or political engagement",
                RequiredDocuments = "DAAD application form; Letter of motivation (max 2 pages); Europass CV; Certified degree certificates and academic transcripts",
                OfficialLink = "https://www.daad.de/en/information-services-for-higher-education-institutions/further-information-on-daad-programmes/helmut-schmidt-programme/",
                Deadline = new DateTime(2027, 7, 31, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0)",
                NumberOfAwards = 150,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 3,
                Title = "Chevening UK Government Scholarships",
                Description = "Funded by the UK Foreign, Commonwealth and Development Office, Chevening offers full financial support for emerging global leaders to pursue a one-year Master's degree at any UK university.",
                UniversityName = "Any Accredited UK University (Oxford, Cambridge, Imperial, UCL)",
                Country = "United Kingdom",
                City = "London",
                DegreeLevel = "Master's",
                FieldOfStudy = "Engineering & Technology",
                ScholarshipType = "Fully Funded",
                LanguageProficiencyRequirement = "IELTS 6.5 or Duolingo / PTE meeting university offer",
                EligibleDegreePrograms = "MSc Renewable Energy, MSc Robotics, MSc Sustainable Computing, MSc Civil Engineering",
                CoverageDetails = "Full university tuition fees; Monthly living allowance; Economy return airfare to the UK; Arrival and departure allowances; UK visa application fee coverage",
                EligibilityCriteria = "Undergraduate degree equivalent to UK upper second-class (2:1) honours; At least 2 years (2800 hours) of work experience; Return to home country for 2 years post-study",
                RequiredDocuments = "Online Chevening application; Two reference letters; Academic transcripts and degree certificates; Valid passport; Three UK Master's course applications",
                OfficialLink = "https://www.chevening.org/scholarships/",
                Deadline = new DateTime(2027, 11, 5, 12, 0, 0, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0)",
                NumberOfAwards = 1500,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 4,
                Title = "UBC International Leader of Tomorrow Award",
                Description = "The University of British Columbia recognizes accomplished international undergraduate applicants who demonstrate exceptional academic achievement, leadership, and financial need.",
                UniversityName = "University of British Columbia",
                Country = "Canada",
                City = "Vancouver",
                DegreeLevel = "Bachelor's",
                FieldOfStudy = "Business & Economics",
                ScholarshipType = "Partially Funded",
                LanguageProficiencyRequirement = "IELTS 6.5 (min 6.0 each) or TOEFL iBT 90",
                EligibleDegreePrograms = "BCom Commerce, BSc Business & Computer Science, BA International Economics",
                CoverageDetails = "Tuition assistance and living support proportional to demonstrated financial need; Renewable for up to 3 additional years of undergraduate study",
                EligibilityCriteria = "Entering UBC directly from secondary school; Nominated by high school counselor or principal; Demonstrated superior academic standing and financial need",
                RequiredDocuments = "Official high school transcripts; Secondary school nomination package; Personal profile essays; Verified family financial assessment forms",
                OfficialLink = "https://you.ubc.ca/financial-planning/scholarships-awards-international-students/",
                Deadline = new DateTime(2027, 12, 1, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "CAD $125",
                NumberOfAwards = 50,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 5,
                Title = "Australia Awards Scholarships",
                Description = "Administered by the Australian Department of Foreign Affairs and Trade, Australia Awards fund full-time Master's degrees to build capacity and leadership in partner countries.",
                UniversityName = "University of Melbourne, ANU, University of Sydney",
                Country = "Australia",
                City = "Canberra",
                DegreeLevel = "Master's",
                FieldOfStudy = "Agriculture & Environment",
                ScholarshipType = "Fully Funded",
                LanguageProficiencyRequirement = "IELTS 6.5 (min 6.0 per band) or PTE Academic 58",
                EligibleDegreePrograms = "Master of Agricultural Sciences, Master of Environmental Economics, Master of Sustainable Development",
                CoverageDetails = "Full tuition fees; Return air travel; Establishment allowance (AUD 5000); Contribution to living expenses; Overseas Student Health Cover (OSHC)",
                EligibilityCriteria = "Citizen of a participating partner country; Minimum age 18 years; Relevant professional work experience in agriculture, climate, or public development",
                RequiredDocuments = "Certified degree certificates and transcripts; Valid IELTS or PTE Academic scorecard; Referee reports; Employment verification letters",
                OfficialLink = "https://www.dfat.gov.au/people-to-people/australia-awards/australia-awards-scholarships",
                Deadline = new DateTime(2027, 4, 30, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0)",
                NumberOfAwards = 1000,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 6,
                Title = "MEXT Japanese Government Scholarship (Research Students)",
                Description = "Japan's Ministry of Education, Culture, Sports, Science and Technology (MEXT) provides full scholarships for international researchers pursuing doctoral or master's degrees in Japan.",
                UniversityName = "University of Tokyo, Kyoto University, Osaka University",
                Country = "Japan",
                City = "Tokyo",
                DegreeLevel = "PhD / Doctorate",
                FieldOfStudy = "Natural Sciences",
                ScholarshipType = "Fully Funded",
                LanguageProficiencyRequirement = "None Required (or JLPT / English medium certificate)",
                EligibleDegreePrograms = "PhD Physics, PhD Chemistry, PhD Materials Science, PhD Molecular Biology",
                CoverageDetails = "Full exemption from entrance, matriculation, and tuition fees; Monthly stipend of JPY 145000 to JPY 148000; Round-trip international airfare",
                EligibilityCriteria = "Under 35 years of age; Completed 16+ years of formal schooling; Strong GPA (3.2/4.0 equivalent or higher); Willingness to learn Japanese",
                RequiredDocuments = "MEXT Application Form; Field of Study and Research Plan; Official academic transcripts; Recommendation letters; Health certificate",
                OfficialLink = "https://www.studyinjapan.go.jp/en/planning/scholarship/mext-scholarship/",
                Deadline = new DateTime(2027, 5, 20, 17, 0, 0, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0)",
                NumberOfAwards = 800,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 7,
                Title = "Swedish Institute Scholarships for Global Professionals (SISGP)",
                Description = "The Swedish Institute supports ambitious professionals worldwide with full funding to pursue full-time Master's degrees in Sweden focused on sustainability and public health.",
                UniversityName = "Karolinska Institutet, KTH Royal Institute, Lund University",
                Country = "Sweden",
                City = "Stockholm",
                DegreeLevel = "Master's",
                FieldOfStudy = "Health & Medicine",
                ScholarshipType = "Fully Funded",
                LanguageProficiencyRequirement = "IELTS 6.5 (no band below 5.5) or TOEFL iBT 90",
                EligibleDegreePrograms = "MSc Global Health, MSc Biomedicine, MSc Public Health Sciences, MSc Health Informatics",
                CoverageDetails = "Full tuition fee coverage paid directly to university; Monthly living allowance of SEK 12000; One-time travel grant of SEK 15000; Health and accident insurance",
                EligibilityCriteria = "Minimum 3000 hours of demonstrated work experience; Proven leadership experience; Admitted to an eligible Swedish Master's program",
                RequiredDocuments = "SI template CV; Two letters of reference; Proof of work and leadership hours; Valid passport copy; Motivation essay",
                OfficialLink = "https://si.se/en/apply/scholarships/swedish-institute-scholarships-for-global-professionals/",
                Deadline = new DateTime(2027, 2, 28, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2027, 8, 25, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "SEK 900 (University Admissions fee)",
                NumberOfAwards = 350,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 8,
                Title = "NL Scholarship (Netherlands International Excellence Grant)",
                Description = "Financed by the Dutch Ministry of Education, Culture and Science alongside Dutch research and applied sciences universities, the NL Scholarship supports talented non-EEA Bachelor's students.",
                UniversityName = "University of Amsterdam, TU Delft, Leiden University",
                Country = "Netherlands",
                City = "Amsterdam",
                DegreeLevel = "Bachelor's",
                FieldOfStudy = "Arts & Design",
                ScholarshipType = "Grant",
                LanguageProficiencyRequirement = "IELTS 6.5 or TOEFL iBT 90",
                EligibleDegreePrograms = "BA Design & Visual Culture, BSc Architecture & Built Environment, BA Media & Culture",
                CoverageDetails = "One-time EUR 5000 cash grant awarded during the first year of study in the Netherlands; Stackable with select institutional fee reductions",
                EligibilityCriteria = "Non-EEA nationality; Applying for a full-time Bachelor's degree at a participating Dutch institution; Never previously studied at a Dutch university",
                RequiredDocuments = "University admission application; Academic transcripts; Creative portfolio (for design tracks); Motivation letter; English proficiency certificate",
                OfficialLink = "https://www.studyinnl.org/finances/nl-scholarship",
                Deadline = new DateTime(2027, 5, 1, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2027, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "EUR 100 (institutional)",
                NumberOfAwards = 1100,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 9,
                Title = "Swiss Government Excellence Postdoctoral Fellowships",
                Description = "Offered by the Swiss Federal Commission for Scholarships (FCS), this fellowship supports highly qualified international postdoctoral researchers conducting independent research at Swiss public universities.",
                UniversityName = "ETH Zurich, EPFL, University of Geneva, University of Zurich",
                Country = "Switzerland",
                City = "Zurich",
                DegreeLevel = "Postdoctoral",
                FieldOfStudy = "Natural Sciences",
                ScholarshipType = "Fellowship",
                LanguageProficiencyRequirement = "None Required (host supervisor confirmation accepted)",
                EligibleDegreePrograms = "Postdoctoral Research in Physics, Biomedical Engineering, Quantum Science, Environmental Chemistry",
                CoverageDetails = "Monthly fellowship stipend of CHF 3500; Mandatory Swiss health insurance coverage; One-time housing allowance (CHF 300); Return flight ticket allowance",
                EligibilityCriteria = "PhD obtained within the past 3 years; Official invitation and supervision confirmation from a professor at a Swiss host university; Strong publication record",
                RequiredDocuments = "FCS application form; Detailed research proposal; Academic CV and publication list; Support letter from Swiss academic host; Two confidential reference letters",
                OfficialLink = "https://www.sbfi.admin.ch/sbfi/en/home/education/scholarships-and-grants/swiss-government-excellence-scholarships.html",
                Deadline = new DateTime(2027, 11, 15, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0)",
                NumberOfAwards = 200,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 10,
                Title = "Chinese Government Scholarship (CSC Senior & General Scholar Program)",
                Description = "Administered by the China Scholarship Council (CSC), this national scholarship supports international students and educators completing specialized diploma, certificate, or visiting scholar training in China.",
                UniversityName = "Tsinghua University, Peking University, Zhejiang University",
                Country = "China",
                City = "Beijing",
                DegreeLevel = "Diploma / Certificate",
                FieldOfStudy = "Education",
                ScholarshipType = "Tuition Waiver",
                LanguageProficiencyRequirement = "JLPT / HSK or IELTS 6.0 (or Duolingo English Test)",
                EligibleDegreePrograms = "International Education Diploma, STEM Teaching Certificate, Mandarin & Pedagogy Non-Degree Track",
                CoverageDetails = "Full tuition fee waiver at host Chinese university; Free on-campus university dormitory accommodation; Comprehensive medical insurance for international scholars",
                EligibilityCriteria = "Non-Chinese citizen in good health; Completed high school diploma or undergraduate degree depending on track; Strong academic and professional references",
                RequiredDocuments = "CSC Online Application Form; Highest diploma notarized copy; Academic transcripts; Study plan in China; Two recommendation letters; Foreigner Physical Examination Form",
                OfficialLink = "https://www.campuschina.org/scholarships/index.html",
                Deadline = new DateTime(2027, 3, 31, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2027, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0)",
                NumberOfAwards = 3000,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 11,
                Title = "Gates Cambridge Scholarship",
                Description = "Funded by the Bill and Melinda Gates Foundation, Gates Cambridge awards full-cost scholarships to outstanding applicants from outside the UK to pursue a postgraduate degree at the University of Cambridge.",
                UniversityName = "University of Cambridge",
                Country = "United Kingdom",
                City = "Cambridge",
                DegreeLevel = "PhD / Doctorate",
                FieldOfStudy = "Law",
                ScholarshipType = "Fully Funded",
                LanguageProficiencyRequirement = "IELTS 7.5 or TOEFL iBT 110",
                EligibleDegreePrograms = "PhD in Law, LLM Master of Law, PhD Criminology, MPhil Public Policy",
                CoverageDetails = "Full Cambridge University composition fee; Maintenance allowance of GBP 21000 per year; One economy single airfare at beginning and end of course; Immigration Health Surcharge and visa costs",
                EligibilityCriteria = "Citizen of any country outside the United Kingdom; Applying for a full-time postgraduate degree at Cambridge; Outstanding intellectual ability and commitment to improving others' lives",
                RequiredDocuments = "Cambridge graduate application; Gates Cambridge 500-word statement; Research proposal; Two academic references and one personal reference; Academic transcripts",
                OfficialLink = "https://www.gatescambridge.org/apply/",
                Deadline = new DateTime(2027, 10, 12, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "GBP 50",
                NumberOfAwards = 80,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 12,
                Title = "Knight-Hennessy Scholars at Stanford University",
                Description = "Knight-Hennessy Scholars develops a multidisciplinary community of future global leaders pursuing graduate degrees across all seven Stanford schools.",
                UniversityName = "Stanford University",
                Country = "United States",
                City = "Stanford",
                DegreeLevel = "PhD / Doctorate",
                FieldOfStudy = "Engineering & Technology",
                ScholarshipType = "Fellowship",
                LanguageProficiencyRequirement = "TOEFL iBT 100 or IELTS 7.0",
                EligibleDegreePrograms = "PhD Electrical Engineering, PhD Bioengineering, MS Computer Science, PhD Aeronautics and Astronautics",
                CoverageDetails = "Full tuition and associated university fees for up to 3 years; Living and academic stipend covering room, board, and books; Annual economy travel stipend for one trip to/from Stanford",
                EligibilityCriteria = "Open to citizens of all countries; Received Bachelor's degree within the past 7 years; Must also gain admission to an eligible full-time Stanford graduate program",
                RequiredDocuments = "Knight-Hennessy online application; Official transcripts; Standardized test scores; Resume; Two recommendation letters; Short-answer essays and video story",
                OfficialLink = "https://knight-hennessy.stanford.edu/admission",
                Deadline = new DateTime(2027, 10, 8, 20, 0, 0, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 9, 20, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0) for KH (departmental fee applies)",
                NumberOfAwards = 100,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 13,
                Title = "Vanier Canada Graduate Scholarships",
                Description = "The Vanier Canada Graduate Scholarships program helps Canadian universities attract and retain world-class doctoral students demonstrating both leadership skills and high scholarly achievement.",
                UniversityName = "University of Toronto, McGill University, University of Waterloo",
                Country = "Canada",
                City = "Toronto",
                DegreeLevel = "PhD / Doctorate",
                FieldOfStudy = "Computer Science & IT",
                ScholarshipType = "Fellowship",
                LanguageProficiencyRequirement = "TOEFL iBT 100 or IELTS 7.5",
                EligibleDegreePrograms = "PhD Computer Science, PhD Machine Learning, PhD Quantum Computing, PhD Software Systems",
                CoverageDetails = "CAD 50000 per year for up to three years of doctoral study; Access to federal research council laboratory grants",
                EligibilityCriteria = "Nominated by only one Canadian university; Pursuing first doctoral degree; First-class average in each of the last two years of full-time study",
                RequiredDocuments = "ResearchNet online application; Canadian Common CV (CCV); Two-page research proposal; Two leadership reference letters; Two academic reference letters; Transcripts",
                OfficialLink = "https://vanier.gc.ca/en/home-accueil.html",
                Deadline = new DateTime(2027, 11, 1, 20, 0, 0, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0)",
                NumberOfAwards = 166,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 14,
                Title = "ETH Zurich Excellence Scholarship & Opportunity Programme (ESOP)",
                Description = "ETH Zurich supports top-performing international Master's applicants with full tuition waiver and living expenses throughout their Master's studies in Zurich.",
                UniversityName = "ETH Zurich",
                Country = "Switzerland",
                City = "Zurich",
                DegreeLevel = "Master's",
                FieldOfStudy = "Computer Science & IT",
                ScholarshipType = "Fully Funded",
                LanguageProficiencyRequirement = "IELTS 7.0 or TOEFL iBT 100",
                EligibleDegreePrograms = "MSc Computer Science, MSc Robotics Systems & Control, MSc Data Science, MSc Cyber Security",
                CoverageDetails = "Full tuition fee waiver for the regular Master's duration; Living and study stipend of CHF 12000 per semester; Dedicated faculty mentorship",
                EligibilityCriteria = "Very good result in Bachelor's degree (top 10 percent of graduating class); Applying for a Master's degree program at ETH Zurich",
                RequiredDocuments = "ETH Master's admission dossier; Pre-proposal for Master's thesis (1-2 pages); Two academic letters of recommendation; Certified transcripts and CV",
                OfficialLink = "https://ethz.ch/students/en/studies/financial/scholarships/excellencescholarship.html",
                Deadline = new DateTime(2027, 11, 30, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 9, 18, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "CHF 150",
                NumberOfAwards = 60,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 15,
                Title = "Deutschlandstipendium National Scholarship Programme",
                Description = "Co-funded by the German federal government and private sponsors, Deutschlandstipendium supports talented and socially engaged students at participating German public universities.",
                UniversityName = "Technical University of Munich (TUM), RWTH Aachen, LMU Munich",
                Country = "Germany",
                City = "Munich",
                DegreeLevel = "Bachelor's",
                FieldOfStudy = "Engineering & Technology",
                ScholarshipType = "Partially Funded",
                LanguageProficiencyRequirement = "None Required (German or English university admission)",
                EligibleDegreePrograms = "BSc Mechanical Engineering, BSc Electrical Engineering, BSc Industrial Design, BSc Informatics",
                CoverageDetails = "Monthly financial grant of EUR 300 independent of parental income; Networking events and internship mentoring with corporate sponsors; Most German public universities remain tuition-free",
                EligibilityCriteria = "Enrolled or admitted full-time at a participating German university; Strong academic record and demonstrated extracurricular or volunteer commitment",
                RequiredDocuments = "University scholarship portal application; Motivation letter; Academic transcripts or Abitur/equivalent certificates; CV and proof of civic engagement",
                OfficialLink = "https://www.deutschlandstipendium.de/deutschlandstipendium/de/home/home_node.html",
                Deadline = new DateTime(2027, 6, 15, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2027, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0)",
                NumberOfAwards = 30000,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 16,
                Title = "Melbourne Research Scholarship (University of Melbourne)",
                Description = "Established by the University of Melbourne, this prestigious graduate research award covers full international tuition fees and provides a generous living stipend for medical and clinical doctoral scholars.",
                UniversityName = "University of Melbourne",
                Country = "Australia",
                City = "Melbourne",
                DegreeLevel = "PhD / Doctorate",
                FieldOfStudy = "Health & Medicine",
                ScholarshipType = "Fully Funded",
                LanguageProficiencyRequirement = "IELTS 6.5 (min 6.0) or PTE Academic 58",
                EligibleDegreePrograms = "PhD Medicine Dentistry & Health Sciences, PhD Biomedical Science, PhD Population & Global Health",
                CoverageDetails = "Full fee offset for up to 4 years; Annual living allowance of AUD 37000 pro-rata; Relocation grant (AUD 3000 for international arrivals); Overseas Student Health Cover",
                EligibilityCriteria = "Applied for and meet entry requirements for a Graduate Research degree at University of Melbourne; Strong research track record and GPA",
                RequiredDocuments = "Graduate Research admission application (automatic consideration); Research proposal; Academic transcripts; Referee reports; English test score",
                OfficialLink = "https://scholarships.unimelb.edu.au/awards/melbourne-research-scholarship",
                Deadline = new DateTime(2027, 10, 31, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "AUD $130",
                NumberOfAwards = 600,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 17,
                Title = "Justus & Louise van Effen Excellence Scholarships (TU Delft)",
                Description = "Aimed at financially supporting outstanding international MSc applicants, this Delft University of Technology scholarship covers tuition fees and contributes to living costs in the Netherlands.",
                UniversityName = "Delft University of Technology (TU Delft)",
                Country = "Netherlands",
                City = "Delft",
                DegreeLevel = "Master's",
                FieldOfStudy = "Engineering & Technology",
                ScholarshipType = "Tuition Waiver",
                LanguageProficiencyRequirement = "IELTS 6.5 or TOEFL iBT 90",
                EligibleDegreePrograms = "MSc Aerospace Engineering, MSc Sustainable Energy Technology, MSc Robotics, MSc Architecture",
                CoverageDetails = "Full international tuition fee waiver per year for a 2-year TU Delft MSc program; Partial contribution toward living expenses; Membership in TU Delft Scholarship club",
                EligibilityCriteria = "Non-EU/EFTA international applicant; Cumulative GPA of 80 percent or higher from a recognized non-Dutch university; Admitted to a TU Delft MSc program",
                RequiredDocuments = "TU Delft MSc application; Scholarship motivation essay (max 500 words); Two reference letters uploaded before deadline; English proficiency certificate",
                OfficialLink = "https://www.tudelft.nl/en/education/practical-matters/scholarships/justus-louise-van-effen-excellence-scholarships",
                Deadline = new DateTime(2027, 12, 1, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "EUR 100",
                NumberOfAwards = 25,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 18,
                Title = "Chalmers University IPOET Tuition Fee Scholarships",
                Description = "Funded by the Swedish Council for Higher Education and Chalmers University of Technology, IPOET offers substantial tuition waivers to top international Master's applicants.",
                UniversityName = "Chalmers University of Technology",
                Country = "Sweden",
                City = "Gothenburg",
                DegreeLevel = "Master's",
                FieldOfStudy = "Computer Science & IT",
                ScholarshipType = "Tuition Waiver",
                LanguageProficiencyRequirement = "IELTS 6.5 (no band below 5.5) or TOEFL iBT 90",
                EligibleDegreePrograms = "MSc Data Science and AI, MSc Computer Systems & Cybersecurity, MSc High-Performance Computer Systems",
                CoverageDetails = "75 percent reduction of total Swedish tuition fees across the 2-year (4-semester) Master's program; May be supplemented with external living stipends",
                EligibilityCriteria = "Non-EU/EEA fee-paying citizens; Ranked Chalmers MSc program as first priority on UniversityAdmissions.se; Demonstrated top academic GPA",
                RequiredDocuments = "UniversityAdmissions.se application; Chalmers IPOET scholarship form; Verified academic transcripts; English test report; Statement of purpose",
                OfficialLink = "https://www.chalmers.se/en/education/fees-and-finance/scholarships/ipoet-scholarships/",
                Deadline = new DateTime(2027, 4, 15, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2027, 8, 30, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "SEK 900",
                NumberOfAwards = 60,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 19,
                Title = "University of Tokyo PEAK Undergraduate Scholarship",
                Description = "Programs in English at Komaba (PEAK) at the University of Tokyo award competitive entrance and tuition grants to top international undergraduate students studying entirely in English.",
                UniversityName = "University of Tokyo",
                Country = "Japan",
                City = "Tokyo",
                DegreeLevel = "Bachelor's",
                FieldOfStudy = "Social Sciences & Humanities",
                ScholarshipType = "Grant",
                LanguageProficiencyRequirement = "TOEFL iBT 90 or IELTS 6.5 (no JLPT required)",
                EligibleDegreePrograms = "BA International Program on Japan in East Asia, BSc International Program on Environmental Sciences",
                CoverageDetails = "Admission fee and full or half tuition exemption; Monthly living grant of JPY 126000 for selected top scholarship nominees; Priority dormitory housing in Komaba",
                EligibilityCriteria = "Completed 12 years of school education outside Japan (or international school curriculum); Strong standardized scores (SAT, ACT, IB, or A-Levels); Academic excellence",
                RequiredDocuments = "PEAK online application; High school transcripts and predicted grades; Standardized test reports; Personal essay; Two school teacher evaluations",
                OfficialLink = "https://peak.c.u-tokyo.ac.jp/",
                Deadline = new DateTime(2027, 12, 10, 15, 0, 0, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "JPY 5000",
                NumberOfAwards = 30,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            },
            new Scholarship
            {
                Id = 20,
                Title = "Schwarzman Scholars Program at Tsinghua University",
                Description = "Schwarzman Scholars is a fully funded one-year Master's in Global Affairs at Tsinghua University in Beijing designed to prepare future leaders in business, economics, and public policy.",
                UniversityName = "Tsinghua University",
                Country = "China",
                City = "Beijing",
                DegreeLevel = "Master's",
                FieldOfStudy = "Business & Economics",
                ScholarshipType = "Fully Funded",
                LanguageProficiencyRequirement = "IELTS 7.0 or TOEFL iBT 100 or Duolingo 130",
                EligibleDegreePrograms = "Master of Management Science in Global Affairs (Economics, Business & Public Policy)",
                CoverageDetails = "Full tuition and academic fees; Private residential room and board at Schwarzman College; Round-trip travel to Beijing; Required health insurance; USD 4000 personal stipend",
                EligibilityCriteria = "Undergraduate degree from an accredited college or university; Between 18 and 28 years of age; Demonstrated leadership potential and academic excellence",
                RequiredDocuments = "Schwarzman online application; Leadership and Statement of Purpose essays; Official university transcripts; Resume; Three letters of recommendation",
                OfficialLink = "https://www.schwarzmanscholars.org/admissions/",
                Deadline = new DateTime(2027, 9, 12, 23, 59, 59, DateTimeKind.Utc),
                StartDate = new DateTime(2028, 8, 20, 0, 0, 0, DateTimeKind.Utc),
                ApplicationFee = "Free ($0)",
                NumberOfAwards = 150,
                IsActive = true,
                PublishedAt = baseDate,
                ViewsCount = 0,
                CreatedAt = baseDate
            }
        );
    }
}
