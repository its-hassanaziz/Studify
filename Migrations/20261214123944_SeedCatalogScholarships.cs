using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Studify.Migrations
{
    /// <inheritdoc />
    public partial class SeedCatalogScholarships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Scholarships",
                columns: new[] { "Id", "ApplicationFee", "City", "Country", "CoverageDetails", "CreatedAt", "Deadline", "DegreeLevel", "Description", "EligibilityCriteria", "EligibleDegreePrograms", "FieldOfStudy", "IsActive", "LanguageProficiencyRequirement", "NumberOfAwards", "OfficialLink", "PublishedAt", "RequiredDocuments", "ScholarshipType", "StartDate", "Title", "UniversityName", "UpdatedAt", "ViewsCount" },
                values: new object[,]
                {
                    { 1, "Free ($0)", "Washington D.C.", "United States", "Full tuition fee waiver; Monthly living stipend ($1800-$2500/month); Round-trip international airfare; Comprehensive health insurance; Academic book and settling-in allowance", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 10, 15, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "The Fulbright Foreign Student Program enables graduate students, young professionals, and artists from abroad to study and conduct research in the United States.", "Minimum 16 years of education (4-year Bachelor's degree); Strong academic standing (minimum 3.0 CGPA out of 4.0); Commitment to returning to home country after completion", "MSc Computer Science, Data Science, Artificial Intelligence, Cybersecurity, Software Engineering", "Computer Science & IT", true, "TOEFL iBT 100 or IELTS 7.5", 4000, "https://foreign.fulbrightonline.org", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Academic transcripts; 3 letters of reference; Statement of purpose; Study and research objectives essay; Valid passport", "Fully Funded", new DateTime(2028, 8, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Fulbright Foreign Student Program 2027-2028", "Selected US Universities via IIE", null, 0 },
                    { 2, "Free ($0)", "Berlin", "Germany", "Full tuition fee exemption; Monthly scholarship stipend of EUR 934; Health insurance coverage; Travel allowance; 6-month preparatory German language course", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 7, 31, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "The DAAD Helmut-Schmidt-Programme offers future leaders from developing countries the opportunity to obtain a Master's degree in disciplines relevant to social, political, and economic development.", "Bachelor's degree with above-average academic results (upper third); Graduation within the last 6 years; Demonstrated civic or political engagement", "Master of Public Policy, Development Studies, International Relations, Public Governance", "Social Sciences & Humanities", true, "IELTS 6.5 or TOEFL iBT 80", 150, "https://www.daad.de/en/information-services-for-higher-education-institutions/further-information-on-daad-programmes/helmut-schmidt-programme/", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "DAAD application form; Letter of motivation (max 2 pages); Europass CV; Certified degree certificates and academic transcripts", "Fully Funded", new DateTime(2028, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DAAD Helmut-Schmidt-Programme (Master's in Public Policy)", "Consortium of German Universities (Hertie School, University of Passau)", null, 0 },
                    { 3, "Free ($0)", "London", "United Kingdom", "Full university tuition fees; Monthly living allowance; Economy return airfare to the UK; Arrival and departure allowances; UK visa application fee coverage", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc), "Master's", "Funded by the UK Foreign, Commonwealth and Development Office, Chevening offers full financial support for emerging global leaders to pursue a one-year Master's degree at any UK university.", "Undergraduate degree equivalent to UK upper second-class (2:1) honours; At least 2 years (2800 hours) of work experience; Return to home country for 2 years post-study", "MSc Renewable Energy, MSc Robotics, MSc Sustainable Computing, MSc Civil Engineering", "Engineering & Technology", true, "IELTS 6.5 or Duolingo / PTE meeting university offer", 1500, "https://www.chevening.org/scholarships/", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Online Chevening application; Two reference letters; Academic transcripts and degree certificates; Valid passport; Three UK Master's course applications", "Fully Funded", new DateTime(2028, 9, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Chevening UK Government Scholarships", "Any Accredited UK University (Oxford, Cambridge, Imperial, UCL)", null, 0 },
                    { 4, "CAD $125", "Vancouver", "Canada", "Tuition assistance and living support proportional to demonstrated financial need; Renewable for up to 3 additional years of undergraduate study", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 1, 23, 59, 59, 0, DateTimeKind.Utc), "Bachelor's", "The University of British Columbia recognizes accomplished international undergraduate applicants who demonstrate exceptional academic achievement, leadership, and financial need.", "Entering UBC directly from secondary school; Nominated by high school counselor or principal; Demonstrated superior academic standing and financial need", "BCom Commerce, BSc Business & Computer Science, BA International Economics", "Business & Economics", true, "IELTS 6.5 (min 6.0 each) or TOEFL iBT 90", 50, "https://you.ubc.ca/financial-planning/scholarships-awards-international-students/", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Official high school transcripts; Secondary school nomination package; Personal profile essays; Verified family financial assessment forms", "Partially Funded", new DateTime(2028, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "UBC International Leader of Tomorrow Award", "University of British Columbia", null, 0 },
                    { 5, "Free ($0)", "Canberra", "Australia", "Full tuition fees; Return air travel; Establishment allowance (AUD 5000); Contribution to living expenses; Overseas Student Health Cover (OSHC)", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 4, 30, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "Administered by the Australian Department of Foreign Affairs and Trade, Australia Awards fund full-time Master's degrees to build capacity and leadership in partner countries.", "Citizen of a participating partner country; Minimum age 18 years; Relevant professional work experience in agriculture, climate, or public development", "Master of Agricultural Sciences, Master of Environmental Economics, Master of Sustainable Development", "Agriculture & Environment", true, "IELTS 6.5 (min 6.0 per band) or PTE Academic 58", 1000, "https://www.dfat.gov.au/people-to-people/australia-awards/australia-awards-scholarships", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Certified degree certificates and transcripts; Valid IELTS or PTE Academic scorecard; Referee reports; Employment verification letters", "Fully Funded", new DateTime(2028, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Australia Awards Scholarships", "University of Melbourne, ANU, University of Sydney", null, 0 },
                    { 6, "Free ($0)", "Tokyo", "Japan", "Full exemption from entrance, matriculation, and tuition fees; Monthly stipend of JPY 145000 to JPY 148000; Round-trip international airfare", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 5, 20, 17, 0, 0, 0, DateTimeKind.Utc), "PhD / Doctorate", "Japan's Ministry of Education, Culture, Sports, Science and Technology (MEXT) provides full scholarships for international researchers pursuing doctoral or master's degrees in Japan.", "Under 35 years of age; Completed 16+ years of formal schooling; Strong GPA (3.2/4.0 equivalent or higher); Willingness to learn Japanese", "PhD Physics, PhD Chemistry, PhD Materials Science, PhD Molecular Biology", "Natural Sciences", true, "None Required (or JLPT / English medium certificate)", 800, "https://www.studyinjapan.go.jp/en/planning/scholarship/mext-scholarship/", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "MEXT Application Form; Field of Study and Research Plan; Official academic transcripts; Recommendation letters; Health certificate", "Fully Funded", new DateTime(2028, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MEXT Japanese Government Scholarship (Research Students)", "University of Tokyo, Kyoto University, Osaka University", null, 0 },
                    { 7, "SEK 900 (University Admissions fee)", "Stockholm", "Sweden", "Full tuition fee coverage paid directly to university; Monthly living allowance of SEK 12000; One-time travel grant of SEK 15000; Health and accident insurance", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 2, 28, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "The Swedish Institute supports ambitious professionals worldwide with full funding to pursue full-time Master's degrees in Sweden focused on sustainability and public health.", "Minimum 3000 hours of demonstrated work experience; Proven leadership experience; Admitted to an eligible Swedish Master's program", "MSc Global Health, MSc Biomedicine, MSc Public Health Sciences, MSc Health Informatics", "Health & Medicine", true, "IELTS 6.5 (no band below 5.5) or TOEFL iBT 90", 350, "https://si.se/en/apply/scholarships/swedish-institute-scholarships-for-global-professionals/", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "SI template CV; Two letters of reference; Proof of work and leadership hours; Valid passport copy; Motivation essay", "Fully Funded", new DateTime(2027, 8, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Swedish Institute Scholarships for Global Professionals (SISGP)", "Karolinska Institutet, KTH Royal Institute, Lund University", null, 0 },
                    { 8, "EUR 100 (institutional)", "Amsterdam", "Netherlands", "One-time EUR 5000 cash grant awarded during the first year of study in the Netherlands; Stackable with select institutional fee reductions", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 5, 1, 23, 59, 59, 0, DateTimeKind.Utc), "Bachelor's", "Financed by the Dutch Ministry of Education, Culture and Science alongside Dutch research and applied sciences universities, the NL Scholarship supports talented non-EEA Bachelor's students.", "Non-EEA nationality; Applying for a full-time Bachelor's degree at a participating Dutch institution; Never previously studied at a Dutch university", "BA Design & Visual Culture, BSc Architecture & Built Environment, BA Media & Culture", "Arts & Design", true, "IELTS 6.5 or TOEFL iBT 90", 1100, "https://www.studyinnl.org/finances/nl-scholarship", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "University admission application; Academic transcripts; Creative portfolio (for design tracks); Motivation letter; English proficiency certificate", "Grant", new DateTime(2027, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "NL Scholarship (Netherlands International Excellence Grant)", "University of Amsterdam, TU Delft, Leiden University", null, 0 },
                    { 9, "Free ($0)", "Zurich", "Switzerland", "Monthly fellowship stipend of CHF 3500; Mandatory Swiss health insurance coverage; One-time housing allowance (CHF 300); Return flight ticket allowance", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 11, 15, 23, 59, 59, 0, DateTimeKind.Utc), "Postdoctoral", "Offered by the Swiss Federal Commission for Scholarships (FCS), this fellowship supports highly qualified international postdoctoral researchers conducting independent research at Swiss public universities.", "PhD obtained within the past 3 years; Official invitation and supervision confirmation from a professor at a Swiss host university; Strong publication record", "Postdoctoral Research in Physics, Biomedical Engineering, Quantum Science, Environmental Chemistry", "Natural Sciences", true, "None Required (host supervisor confirmation accepted)", 200, "https://www.sbfi.admin.ch/sbfi/en/home/education/scholarships-and-grants/swiss-government-excellence-scholarships.html", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "FCS application form; Detailed research proposal; Academic CV and publication list; Support letter from Swiss academic host; Two confidential reference letters", "Fellowship", new DateTime(2028, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Swiss Government Excellence Postdoctoral Fellowships", "ETH Zurich, EPFL, University of Geneva, University of Zurich", null, 0 },
                    { 10, "Free ($0)", "Beijing", "China", "Full tuition fee waiver at host Chinese university; Free on-campus university dormitory accommodation; Comprehensive medical insurance for international scholars", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 3, 31, 23, 59, 59, 0, DateTimeKind.Utc), "Diploma / Certificate", "Administered by the China Scholarship Council (CSC), this national scholarship supports international students and educators completing specialized diploma, certificate, or visiting scholar training in China.", "Non-Chinese citizen in good health; Completed high school diploma or undergraduate degree depending on track; Strong academic and professional references", "International Education Diploma, STEM Teaching Certificate, Mandarin & Pedagogy Non-Degree Track", "Education", true, "JLPT / HSK or IELTS 6.0 (or Duolingo English Test)", 3000, "https://www.campuschina.org/scholarships/index.html", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "CSC Online Application Form; Highest diploma notarized copy; Academic transcripts; Study plan in China; Two recommendation letters; Foreigner Physical Examination Form", "Tuition Waiver", new DateTime(2027, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chinese Government Scholarship (CSC Senior & General Scholar Program)", "Tsinghua University, Peking University, Zhejiang University", null, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
