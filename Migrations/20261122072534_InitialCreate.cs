using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Studify.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Scholarships",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UniversityName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DegreeLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FieldOfStudy = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ScholarshipType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LanguageProficiencyRequirement = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EligibleDegreePrograms = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CoverageDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EligibilityCriteria = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequiredDocuments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfficialLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Deadline = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApplicationFee = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NumberOfAwards = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ViewsCount = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scholarships", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CurrentDegreeLevel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FieldOfStudy = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ReceiveNewScholarshipAlerts = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScholarshipUpdates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScholarshipId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdateType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NotificationSent = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScholarshipUpdates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScholarshipUpdates_Scholarships_ScholarshipId",
                        column: x => x.ScholarshipId,
                        principalTable: "Scholarships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScholarshipAlertPreferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DegreeLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FieldOfStudy = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ScholarshipType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SubscribedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScholarshipAlertPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScholarshipAlertPreferences_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScholarshipBookmarks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ScholarshipId = table.Column<int>(type: "int", nullable: false),
                    BookmarkedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScholarshipBookmarks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScholarshipBookmarks_Scholarships_ScholarshipId",
                        column: x => x.ScholarshipId,
                        principalTable: "Scholarships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScholarshipBookmarks_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScholarshipSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ScholarshipId = table.Column<int>(type: "int", nullable: false),
                    SubscribedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NotifyDeadlineAlerts = table.Column<bool>(type: "bit", nullable: false),
                    NotifyUpdateAlerts = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScholarshipSubscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScholarshipSubscriptions_Scholarships_ScholarshipId",
                        column: x => x.ScholarshipId,
                        principalTable: "Scholarships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScholarshipSubscriptions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Scholarships",
                columns: new[] { "Id", "ApplicationFee", "City", "Country", "CoverageDetails", "CreatedAt", "Deadline", "DegreeLevel", "Description", "EligibilityCriteria", "EligibleDegreePrograms", "FieldOfStudy", "IsActive", "LanguageProficiencyRequirement", "NumberOfAwards", "OfficialLink", "RequiredDocuments", "ScholarshipType", "StartDate", "Title", "UniversityName", "UpdatedAt", "ViewsCount" },
                values: new object[,]
                {
                    { 1, "Free ($0)", "Washington D.C.", "United States", "Full tuition fee waiver, monthly living stipend ($1,800 - $2,500/month), round-trip international airfare, comprehensive health insurance, and academic book allowances.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 15, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "The Fulbright Foreign Student Program enables graduate students, young professionals, and artists from abroad to study and conduct research in the United States.", "Minimum 16 years of education (equivalent to a 4-year Bachelor's degree), strong academic standing (minimum 3.0 CGPA out of 4.0), and commitment to returning to home country.", "MSc Computer Science, Data Science, Artificial Intelligence, Cybersecurity, Software Engineering", "Computer Science & IT", true, "TOEFL iBT 100 or IELTS 7.5", 4000, "https://foreign.fulbrightonline.org", "Academic transcripts, 3 letters of reference, statement of purpose, study/research objectives essay, and valid passport.", "Fully Funded", new DateTime(2027, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Fulbright Foreign Student Program 2026-2027", "Selected US Universities via IIE", null, 1240 },
                    { 2, "Free ($0)", "Berlin", "Germany", "Tuition exemption, monthly scholarship rate of 934 Euros, health insurance subsidies, travel allowance, and 6-month preparatory German language course.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 31, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "The DAAD Helmut-Schmidt-Programme offers future leaders from developing countries the opportunity to obtain a Master's degree in disciplines that are especially relevant for the social, political, and economic development of their home countries.", "Bachelor's degree with well above-average results (upper third), graduation within the last 6 years, civic/political engagement.", "Public Policy, Development Studies, Economics, International Relations, Public Governance", "Social Sciences & Humanities", true, "IELTS 6.5 or TOEFL iBT 80", 150, "https://www.daad.de/en/information-services-for-higher-education-institutions/further-information-on-daad-programmes/helmut-schmidt-programme/", "DAAD application form, letter of motivation (max 2 pages), curriculum vitae in Europass format, copies of academic degrees and transcripts.", "Fully Funded", new DateTime(2027, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DAAD Helmut-Schmidt-Programme (Master's in Public Policy and Good Governance)", "Consortium of German Universities (e.g., University of Passau, Hertie School)", null, 890 },
                    { 3, "Free ($0)", "London", "United Kingdom", "Full university tuition fees, monthly living allowance, economy travel to and from the UK, arrival allowance, homeward departure allowance, cost of one visa application.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc), "Master's", "Chevening is the UK government's global scholarship programme, funded by the Foreign, Commonwealth and Development Office and partner organisations. It offers awards to study in the UK for one year on a fully funded Master's degree course.", "Undergraduate degree equivalent to an upper second-class 2:1 honours degree in the UK, at least 2 years (2,800 hours) of work experience, return to home country for a minimum of 2 years post-study.", "MSc Advanced Mechanical Engineering, MSc Renewable Energy, MSc Robotics, MSc Sustainable Computing", "Engineering & Technology", true, "IELTS 6.5 or equivalent meet university requirement", 1500, "https://www.chevening.org/scholarships/", "Chevening online application, 2 references, education credentials, valid passport, and 3 eligible UK university course choices.", "Fully Funded", new DateTime(2027, 9, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Chevening Scholarship 2026", "Any UK University (Oxford, Cambridge, Imperial, UCL, Edinburgh, etc.)", null, 2150 },
                    { 4, "Free ($0)", "Tokyo", "Japan", "Exemption from entrance examination fee, matriculation fee and tuition; round-trip airfare ticket; monthly allowance of 145,000 JPY to 148,000 JPY.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 17, 0, 0, 0, DateTimeKind.Utc), "PhD / Doctorate", "The Ministry of Education, Culture, Sports, Science and Technology (MEXT) of Japan offers scholarships to international students who wish to study in graduate courses at Japanese universities.", "Under 35 years of age, completed 16 years of schooling, GPA of 3.2/4.0 or equivalent, willingness to learn the Japanese language.", "PhD Physics, PhD Chemistry, PhD Materials Science, PhD Molecular Biology", "Natural Sciences", true, "English Proficiency Certificate or JLPT (no mandatory test score if instruction is in English)", 800, "https://www.studyinjapan.go.jp/en/planning/scholarship/mext-scholarship/", "Application form, Field of Study and Research Plan, Academic transcripts, Recommendation letters, Medical certificate, Abstracts of theses.", "Fully Funded", new DateTime(2027, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MEXT Japanese Government Scholarship (Research Students)", "University of Tokyo, Kyoto University, Osaka University", null, 760 },
                    { 5, "SEK 900 (University Admissions Sweden fee)", "Stockholm", "Sweden", "Full tuition fee coverage paid directly to the Swedish university, monthly living allowance of SEK 12,000, travel grant of SEK 15,000, and insurance against illness and accident.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 28, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "The Swedish Institute provides scholarships for master's degree studies in Sweden to ambitious professionals who demonstrate leadership and sustainable development dedication.", "Minimum of 3,000 hours of demonstrated work experience, demonstrated leadership experience from current or previous employment, admitted to an eligible master's program.", "MSc Global Health, MSc Biomedicine, MSc Public Health Sciences, MSc Health Informatics", "Health & Medicine", true, "IELTS 6.5 with no band below 5.5 / TOEFL iBT 90", 350, "https://si.se/en/apply/scholarships/swedish-institute-scholarships-for-global-professionals/", "Curriculum vitae (SI template), 2 letters of reference, proof of work and leadership experience, copy of passport.", "Fully Funded", new DateTime(2026, 8, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Swedish Institute Scholarships for Global Professionals (SISGP)", "Karolinska Institutet, KTH Royal Institute of Technology, Lund University", null, 980 },
                    { 6, "Free ($0)", "Canberra", "Australia", "Full tuition fees, return air travel, establishment allowance (AUD $5,000), contribution to living expenses (CLE), Overseas Student Health Cover (OSHC), and introductory academic program.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 30, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "Australia Awards Scholarships are long-term awards administered by the Department of Foreign Affairs and Trade. They aim to contribute to the development needs of Australia's partner countries.", "Citizen of participating country, minimum age 18, minimum 2 years of professional experience in field related to study program.", "Master of International Development, Master of Public Administration, Master of Environmental Economics", "Business & Economics", true, "IELTS 6.5 (minimum 6.0 in each band) or PTE Academic 58", 1000, "https://www.dfat.gov.au/people-to-people/australia-awards/australia-awards-scholarships", "Certified degree certificates and transcripts, IELTS/PTE certificate, birth certificate, referee reports, employment verification letters.", "Fully Funded", new DateTime(2027, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Australia Awards Scholarships", "University of Melbourne, Australian National University, University of Sydney", null, 1120 },
                    { 7, "Institutional application fee applies", "Toronto", "Canada", "$50,000 CAD per year for up to three years during doctoral studies.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 1, 20, 0, 0, 0, DateTimeKind.Utc), "PhD / Doctorate", "The Vanier Canada Graduate Scholarships program helps Canadian institutions attract highly qualified doctoral students. Valued at $50,000 per year for three years.", "Nominated by only one Canadian institution, pursuing first doctoral degree, first-class average in each of the last two years of full-time study, significant research potential.", "PhD Computer Science, PhD Electrical & Computer Engineering, PhD Quantum Information", "Computer Science & IT", true, "TOEFL iBT 100 or IELTS 7.5", 166, "https://vanier.gc.ca/en/home-accueil.html", "ResearchNet application, CCV (Canadian Common CV), research proposal (max 2 pages), 2 leadership reference letters, 2 academic reference letters, transcripts.", "Fully Funded", new DateTime(2027, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Vanier Canada Graduate Scholarships", "University of Toronto, McGill University, UBC Vancouver", null, 1430 },
                    { 8, "$125 CAD", "Vancouver", "Canada", "Tuition assistance and living stipend proportional to demonstrated financial need, renewable for up to three additional years of undergraduate study.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 1, 23, 59, 59, 0, DateTimeKind.Utc), "Bachelor's", "UBC recognizes accomplished undergraduate international students who display exceptional academic achievement, intellectual curiosity, leadership skills, and involvement in student affairs and community service.", "Applying for direct entry into a four-year undergraduate degree program, nominated by high school, demonstrate financial need.", "BSc Computer Science, BSc Applied Biology, BCom Commerce, BASc Civil Engineering", "Computer Science & IT", true, "IELTS 6.5 (minimum 6.0 each) or TOEFL iBT 90", 50, "https://you.ubc.ca/financial-planning/scholarships-awards-international-students/", "High school transcripts, official nomination package from secondary school, personal statement, extracurricular portfolio.", "Partially Funded", new DateTime(2027, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "University of British Columbia International Leader of Tomorrow Award", "University of British Columbia", null, 670 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Country", "CreatedAt", "CurrentDegreeLevel", "Email", "FieldOfStudy", "FullName", "IsActive", "PasswordHash", "PhoneNumber", "ReceiveNewScholarshipAlerts", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "United States", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "admin@studify.com", null, "Admin User", true, "AQAAAAEAACcQAAAAEHashedAdminPasswordSample123==", null, false, "Admin", null },
                    { 2, "Pakistan", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bachelor's", "student@studify.com", "Computer Science", "John Doe", true, "AQAAAAEAACcQAAAAEHashedStudentPasswordSample123==", null, true, "Student", null }
                });

            migrationBuilder.InsertData(
                table: "ScholarshipAlertPreferences",
                columns: new[] { "Id", "Country", "DegreeLevel", "FieldOfStudy", "IsActive", "ScholarshipType", "SubscribedAt", "UserId" },
                values: new object[] { 1, "United States", "Master's", "Computer Science & IT", true, "Fully Funded", new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), 2 });

            migrationBuilder.InsertData(
                table: "ScholarshipBookmarks",
                columns: new[] { "Id", "BookmarkedAt", "Notes", "ScholarshipId", "UserId" },
                values: new object[] { 1, new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Prepare statement of purpose and reach out to recommenders before October.", 1, 2 });

            migrationBuilder.InsertData(
                table: "ScholarshipSubscriptions",
                columns: new[] { "Id", "IsActive", "NotifyDeadlineAlerts", "NotifyUpdateAlerts", "ScholarshipId", "SubscribedAt", "UserId" },
                values: new object[] { 1, true, true, true, 1, new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), 2 });

            migrationBuilder.CreateIndex(
                name: "IX_ScholarshipAlertPreferences_UserId",
                table: "ScholarshipAlertPreferences",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ScholarshipBookmarks_ScholarshipId",
                table: "ScholarshipBookmarks",
                column: "ScholarshipId");

            migrationBuilder.CreateIndex(
                name: "IX_ScholarshipBookmarks_UserId_ScholarshipId",
                table: "ScholarshipBookmarks",
                columns: new[] { "UserId", "ScholarshipId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Scholarships_Country",
                table: "Scholarships",
                column: "Country");

            migrationBuilder.CreateIndex(
                name: "IX_Scholarships_Deadline",
                table: "Scholarships",
                column: "Deadline");

            migrationBuilder.CreateIndex(
                name: "IX_Scholarships_DegreeLevel",
                table: "Scholarships",
                column: "DegreeLevel");

            migrationBuilder.CreateIndex(
                name: "IX_Scholarships_FieldOfStudy",
                table: "Scholarships",
                column: "FieldOfStudy");

            migrationBuilder.CreateIndex(
                name: "IX_Scholarships_IsActive",
                table: "Scholarships",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Scholarships_ScholarshipType",
                table: "Scholarships",
                column: "ScholarshipType");

            migrationBuilder.CreateIndex(
                name: "IX_ScholarshipSubscriptions_ScholarshipId",
                table: "ScholarshipSubscriptions",
                column: "ScholarshipId");

            migrationBuilder.CreateIndex(
                name: "IX_ScholarshipSubscriptions_UserId_ScholarshipId",
                table: "ScholarshipSubscriptions",
                columns: new[] { "UserId", "ScholarshipId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScholarshipUpdates_ScholarshipId",
                table: "ScholarshipUpdates",
                column: "ScholarshipId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScholarshipAlertPreferences");

            migrationBuilder.DropTable(
                name: "ScholarshipBookmarks");

            migrationBuilder.DropTable(
                name: "ScholarshipSubscriptions");

            migrationBuilder.DropTable(
                name: "ScholarshipUpdates");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Scholarships");
        }
    }
}
