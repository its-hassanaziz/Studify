using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Studify.Migrations
{
    /// <inheritdoc />
    public partial class SeedCatalogScholarshipsPart2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Scholarships",
                columns: new[] { "Id", "ApplicationFee", "City", "Country", "CoverageDetails", "CreatedAt", "Deadline", "DegreeLevel", "Description", "EligibilityCriteria", "EligibleDegreePrograms", "FieldOfStudy", "IsActive", "LanguageProficiencyRequirement", "NumberOfAwards", "OfficialLink", "PublishedAt", "RequiredDocuments", "ScholarshipType", "StartDate", "Title", "UniversityName", "UpdatedAt", "ViewsCount" },
                values: new object[,]
                {
                    { 11, "GBP 50", "Cambridge", "United Kingdom", "Full Cambridge University composition fee; Maintenance allowance of GBP 21000 per year; One economy single airfare at beginning and end of course; Immigration Health Surcharge and visa costs", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 10, 12, 23, 59, 59, 0, DateTimeKind.Utc), "PhD / Doctorate", "Funded by the Bill and Melinda Gates Foundation, Gates Cambridge awards full-cost scholarships to outstanding applicants from outside the UK to pursue a postgraduate degree at the University of Cambridge.", "Citizen of any country outside the United Kingdom; Applying for a full-time postgraduate degree at Cambridge; Outstanding intellectual ability and commitment to improving others' lives", "PhD in Law, LLM Master of Law, PhD Criminology, MPhil Public Policy", "Law", true, "IELTS 7.5 or TOEFL iBT 110", 80, "https://www.gatescambridge.org/apply/", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Cambridge graduate application; Gates Cambridge 500-word statement; Research proposal; Two academic references and one personal reference; Academic transcripts", "Fully Funded", new DateTime(2028, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Gates Cambridge Scholarship", "University of Cambridge", null, 0 },
                    { 12, "Free ($0) for KH (departmental fee applies)", "Stanford", "United States", "Full tuition and associated university fees for up to 3 years; Living and academic stipend covering room, board, and books; Annual economy travel stipend for one trip to/from Stanford", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 10, 8, 20, 0, 0, 0, DateTimeKind.Utc), "PhD / Doctorate", "Knight-Hennessy Scholars develops a multidisciplinary community of future global leaders pursuing graduate degrees across all seven Stanford schools.", "Open to citizens of all countries; Received Bachelor's degree within the past 7 years; Must also gain admission to an eligible full-time Stanford graduate program", "PhD Electrical Engineering, PhD Bioengineering, MS Computer Science, PhD Aeronautics and Astronautics", "Engineering & Technology", true, "TOEFL iBT 100 or IELTS 7.0", 100, "https://knight-hennessy.stanford.edu/admission", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Knight-Hennessy online application; Official transcripts; Standardized test scores; Resume; Two recommendation letters; Short-answer essays and video story", "Fellowship", new DateTime(2028, 9, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Knight-Hennessy Scholars at Stanford University", "Stanford University", null, 0 },
                    { 13, "Free ($0)", "Toronto", "Canada", "CAD 50000 per year for up to three years of doctoral study; Access to federal research council laboratory grants", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 11, 1, 20, 0, 0, 0, DateTimeKind.Utc), "PhD / Doctorate", "The Vanier Canada Graduate Scholarships program helps Canadian universities attract and retain world-class doctoral students demonstrating both leadership skills and high scholarly achievement.", "Nominated by only one Canadian university; Pursuing first doctoral degree; First-class average in each of the last two years of full-time study", "PhD Computer Science, PhD Machine Learning, PhD Quantum Computing, PhD Software Systems", "Computer Science & IT", true, "TOEFL iBT 100 or IELTS 7.5", 166, "https://vanier.gc.ca/en/home-accueil.html", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "ResearchNet online application; Canadian Common CV (CCV); Two-page research proposal; Two leadership reference letters; Two academic reference letters; Transcripts", "Fellowship", new DateTime(2028, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Vanier Canada Graduate Scholarships", "University of Toronto, McGill University, University of Waterloo", null, 0 },
                    { 14, "CHF 150", "Zurich", "Switzerland", "Full tuition fee waiver for the regular Master's duration; Living and study stipend of CHF 12000 per semester; Dedicated faculty mentorship", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 11, 30, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "ETH Zurich supports top-performing international Master's applicants with full tuition waiver and living expenses throughout their Master's studies in Zurich.", "Very good result in Bachelor's degree (top 10 percent of graduating class); Applying for a Master's degree program at ETH Zurich", "MSc Computer Science, MSc Robotics Systems & Control, MSc Data Science, MSc Cyber Security", "Computer Science & IT", true, "IELTS 7.0 or TOEFL iBT 100", 60, "https://ethz.ch/students/en/studies/financial/scholarships/excellencescholarship.html", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "ETH Master's admission dossier; Pre-proposal for Master's thesis (1-2 pages); Two academic letters of recommendation; Certified transcripts and CV", "Fully Funded", new DateTime(2028, 9, 18, 0, 0, 0, 0, DateTimeKind.Utc), "ETH Zurich Excellence Scholarship & Opportunity Programme (ESOP)", "ETH Zurich", null, 0 },
                    { 15, "Free ($0)", "Munich", "Germany", "Monthly financial grant of EUR 300 independent of parental income; Networking events and internship mentoring with corporate sponsors; Most German public universities remain tuition-free", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 6, 15, 23, 59, 59, 0, DateTimeKind.Utc), "Bachelor's", "Co-funded by the German federal government and private sponsors, Deutschlandstipendium supports talented and socially engaged students at participating German public universities.", "Enrolled or admitted full-time at a participating German university; Strong academic record and demonstrated extracurricular or volunteer commitment", "BSc Mechanical Engineering, BSc Electrical Engineering, BSc Industrial Design, BSc Informatics", "Engineering & Technology", true, "None Required (German or English university admission)", 30000, "https://www.deutschlandstipendium.de/deutschlandstipendium/de/home/home_node.html", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "University scholarship portal application; Motivation letter; Academic transcripts or Abitur/equivalent certificates; CV and proof of civic engagement", "Partially Funded", new DateTime(2027, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Deutschlandstipendium National Scholarship Programme", "Technical University of Munich (TUM), RWTH Aachen, LMU Munich", null, 0 },
                    { 16, "AUD $130", "Melbourne", "Australia", "Full fee offset for up to 4 years; Annual living allowance of AUD 37000 pro-rata; Relocation grant (AUD 3000 for international arrivals); Overseas Student Health Cover", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 10, 31, 23, 59, 59, 0, DateTimeKind.Utc), "PhD / Doctorate", "Established by the University of Melbourne, this prestigious graduate research award covers full international tuition fees and provides a generous living stipend for medical and clinical doctoral scholars.", "Applied for and meet entry requirements for a Graduate Research degree at University of Melbourne; Strong research track record and GPA", "PhD Medicine Dentistry & Health Sciences, PhD Biomedical Science, PhD Population & Global Health", "Health & Medicine", true, "IELTS 6.5 (min 6.0) or PTE Academic 58", 600, "https://scholarships.unimelb.edu.au/awards/melbourne-research-scholarship", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Graduate Research admission application (automatic consideration); Research proposal; Academic transcripts; Referee reports; English test score", "Fully Funded", new DateTime(2028, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Melbourne Research Scholarship (University of Melbourne)", "University of Melbourne", null, 0 },
                    { 17, "EUR 100", "Delft", "Netherlands", "Full international tuition fee waiver per year for a 2-year TU Delft MSc program; Partial contribution toward living expenses; Membership in TU Delft Scholarship club", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 1, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "Aimed at financially supporting outstanding international MSc applicants, this Delft University of Technology scholarship covers tuition fees and contributes to living costs in the Netherlands.", "Non-EU/EFTA international applicant; Cumulative GPA of 80 percent or higher from a recognized non-Dutch university; Admitted to a TU Delft MSc program", "MSc Aerospace Engineering, MSc Sustainable Energy Technology, MSc Robotics, MSc Architecture", "Engineering & Technology", true, "IELTS 6.5 or TOEFL iBT 90", 25, "https://www.tudelft.nl/en/education/practical-matters/scholarships/justus-louise-van-effen-excellence-scholarships", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "TU Delft MSc application; Scholarship motivation essay (max 500 words); Two reference letters uploaded before deadline; English proficiency certificate", "Tuition Waiver", new DateTime(2028, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Justus & Louise van Effen Excellence Scholarships (TU Delft)", "Delft University of Technology (TU Delft)", null, 0 },
                    { 18, "SEK 900", "Gothenburg", "Sweden", "75 percent reduction of total Swedish tuition fees across the 2-year (4-semester) Master's program; May be supplemented with external living stipends", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 4, 15, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "Funded by the Swedish Council for Higher Education and Chalmers University of Technology, IPOET offers substantial tuition waivers to top international Master's applicants.", "Non-EU/EEA fee-paying citizens; Ranked Chalmers MSc program as first priority on UniversityAdmissions.se; Demonstrated top academic GPA", "MSc Data Science and AI, MSc Computer Systems & Cybersecurity, MSc High-Performance Computer Systems", "Computer Science & IT", true, "IELTS 6.5 (no band below 5.5) or TOEFL iBT 90", 60, "https://www.chalmers.se/en/education/fees-and-finance/scholarships/ipoet-scholarships/", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "UniversityAdmissions.se application; Chalmers IPOET scholarship form; Verified academic transcripts; English test report; Statement of purpose", "Tuition Waiver", new DateTime(2027, 8, 30, 0, 0, 0, 0, DateTimeKind.Utc), "Chalmers University IPOET Tuition Fee Scholarships", "Chalmers University of Technology", null, 0 },
                    { 19, "JPY 5000", "Tokyo", "Japan", "Admission fee and full or half tuition exemption; Monthly living grant of JPY 126000 for selected top scholarship nominees; Priority dormitory housing in Komaba", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 10, 15, 0, 0, 0, DateTimeKind.Utc), "Bachelor's", "Programs in English at Komaba (PEAK) at the University of Tokyo award competitive entrance and tuition grants to top international undergraduate students studying entirely in English.", "Completed 12 years of school education outside Japan (or international school curriculum); Strong standardized scores (SAT, ACT, IB, or A-Levels); Academic excellence", "BA International Program on Japan in East Asia, BSc International Program on Environmental Sciences", "Social Sciences & Humanities", true, "TOEFL iBT 90 or IELTS 6.5 (no JLPT required)", 30, "https://peak.c.u-tokyo.ac.jp/", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "PEAK online application; High school transcripts and predicted grades; Standardized test reports; Personal essay; Two school teacher evaluations", "Grant", new DateTime(2028, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "University of Tokyo PEAK Undergraduate Scholarship", "University of Tokyo", null, 0 },
                    { 20, "Free ($0)", "Beijing", "China", "Full tuition and academic fees; Private residential room and board at Schwarzman College; Round-trip travel to Beijing; Required health insurance; USD 4000 personal stipend", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 9, 12, 23, 59, 59, 0, DateTimeKind.Utc), "Master's", "Schwarzman Scholars is a fully funded one-year Master's in Global Affairs at Tsinghua University in Beijing designed to prepare future leaders in business, economics, and public policy.", "Undergraduate degree from an accredited college or university; Between 18 and 28 years of age; Demonstrated leadership potential and academic excellence", "Master of Management Science in Global Affairs (Economics, Business & Public Policy)", "Business & Economics", true, "IELTS 7.0 or TOEFL iBT 100 or Duolingo 130", 150, "https://www.schwarzmanscholars.org/admissions/", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Schwarzman online application; Leadership and Statement of Purpose essays; Official university transcripts; Resume; Three letters of recommendation", "Fully Funded", new DateTime(2028, 8, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Schwarzman Scholars Program at Tsinghua University", "Tsinghua University", null, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Scholarships",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
