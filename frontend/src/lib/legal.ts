export interface LegalSection {
  heading: string;
  body: string[];
}

export interface LegalDoc {
  title: string;
  updated: string;
  intro: string;
  disclaimer: string;
  sections: LegalSection[];
}

const UPDATED = "2026-06-05";

/*
  Original Epoch-specific legal copy (not derived from any third party). Provided
  as a practical template that reflects what Epoch actually stores and does; it
  is not legal advice and should be reviewed before production use.
*/

const privacyEn: LegalDoc = {
  title: "Privacy Policy",
  updated: UPDATED,
  intro:
    "This Privacy Policy explains what information Epoch collects, why it is collected, and the choices you have. Epoch is a tool for tracking the time you spend writing code.",
  disclaimer: "This document is a general template and not legal advice.",
  sections: [
    {
      heading: "Information we collect",
      body: [
        "Account information: the email address you sign up with and a securely hashed version of your password. Your email is used to sign you in and to send verification codes.",
        "Coding activity: when you connect an editor, Epoch receives periodic heartbeats. Each heartbeat records the editor you use, your operating system, the active project, the programming language, the current file name, the activity duration, and a timestamp.",
        "API keys: keys you create to send heartbeats are stored only as a hash. The full key is shown to you once and is never kept in readable form.",
        "Preferences: your interface language, theme, and whether you appear on the public leaderboard.",
      ],
    },
    {
      heading: "How we use your information",
      body: [
        "To show your personal dashboard and aggregated statistics.",
        "To verify your email address and keep your account secure.",
        "To display the public leaderboard, but only if you have opted in.",
      ],
    },
    {
      heading: "Cookies",
      body: [
        "Epoch uses only strictly necessary cookies. Authentication cookies keep you signed in and are stored as httpOnly, Secure cookies that JavaScript cannot read. A language cookie remembers your chosen interface language. Epoch does not use advertising or third-party tracking cookies.",
      ],
    },
    {
      heading: "The public leaderboard",
      body: [
        "The leaderboard is disabled unless you opt in. When enabled, only an anonymous identifier derived from your account (for example, User #1234) and your total tracked time are shown. Your email address and individual projects are never published.",
      ],
    },
    {
      heading: "Sharing your information",
      body: [
        "We do not sell your data. Information is shared only with the service providers required to operate Epoch, such as an email provider used to deliver verification messages, and only to the extent needed to provide the service or where required by law.",
      ],
    },
    {
      heading: "Data retention and deletion",
      body: [
        "You can delete your account at any time from the settings. Deleting your account permanently removes your profile, API keys, heartbeats, and aggregated statistics.",
      ],
    },
    {
      heading: "Exporting your data",
      body: [
        "You can export your aggregated tracking data as JSON or CSV at any time from the settings.",
      ],
    },
    {
      heading: "Security",
      body: [
        "Passwords are hashed with bcrypt, refresh tokens and API keys are stored only as hashes, access tokens are signed with asymmetric keys, and traffic is served over encrypted connections.",
      ],
    },
    {
      heading: "Your rights",
      body: [
        "Depending on where you live, you may have the right to access, correct, export, or delete your personal data. The dashboard, export, and account-deletion features help you exercise these rights; for anything else you can contact the operator of this Epoch instance.",
      ],
    },
    {
      heading: "Changes to this policy",
      body: [
        "We may update this policy from time to time. Material changes are reflected by updating the date shown at the top of this page.",
      ],
    },
    {
      heading: "Contact",
      body: [
        "If you have questions about this policy, please contact the operator of this Epoch instance.",
      ],
    },
  ],
};

const privacyDe: LegalDoc = {
  title: "Datenschutzerklärung",
  updated: UPDATED,
  intro:
    "Diese Datenschutzerklärung erklärt, welche Informationen Epoch erfasst, warum sie erfasst werden und welche Wahlmöglichkeiten du hast. Epoch ist ein Werkzeug, um die Zeit zu erfassen, die du mit Programmieren verbringst.",
  disclaimer: "Dieses Dokument ist eine allgemeine Vorlage und keine Rechtsberatung.",
  sections: [
    {
      heading: "Informationen, die wir erfassen",
      body: [
        "Kontoinformationen: die E-Mail-Adresse, mit der du dich registrierst, sowie eine sicher gehashte Version deines Passworts. Deine E-Mail dient der Anmeldung und dem Versand von Bestätigungscodes.",
        "Programmieraktivität: Wenn du einen Editor verbindest, empfängt Epoch regelmässige Heartbeats. Jeder Heartbeat erfasst den verwendeten Editor, dein Betriebssystem, das aktive Projekt, die Programmiersprache, den aktuellen Dateinamen, die Dauer der Aktivität und einen Zeitstempel.",
        "API-Schlüssel: Schlüssel, die du zum Senden von Heartbeats erstellst, werden nur als Hash gespeichert. Der vollständige Schlüssel wird dir einmalig angezeigt und nie in lesbarer Form aufbewahrt.",
        "Präferenzen: deine Sprache, dein Design und ob du auf der öffentlichen Bestenliste erscheinst.",
      ],
    },
    {
      heading: "Wie wir deine Informationen verwenden",
      body: [
        "Um dir dein persönliches Dashboard und aggregierte Statistiken anzuzeigen.",
        "Um deine E-Mail-Adresse zu bestätigen und dein Konto zu schützen.",
        "Um die öffentliche Bestenliste anzuzeigen, aber nur, wenn du dich dafür entschieden hast.",
      ],
    },
    {
      heading: "Cookies",
      body: [
        "Epoch verwendet ausschliesslich notwendige Cookies. Authentifizierungs-Cookies halten dich angemeldet und werden als httpOnly- und Secure-Cookies gespeichert, die JavaScript nicht lesen kann. Ein Sprach-Cookie merkt sich deine gewählte Sprache. Epoch verwendet keine Werbe- oder Tracking-Cookies von Dritten.",
      ],
    },
    {
      heading: "Die öffentliche Bestenliste",
      body: [
        "Die Bestenliste ist deaktiviert, sofern du sie nicht aktivierst. Wenn aktiviert, werden nur eine aus deinem Konto abgeleitete anonyme Kennung (zum Beispiel User #1234) und deine gesamte erfasste Zeit angezeigt. Deine E-Mail-Adresse und einzelne Projekte werden nie veröffentlicht.",
      ],
    },
    {
      heading: "Weitergabe deiner Informationen",
      body: [
        "Wir verkaufen deine Daten nicht. Informationen werden nur an die zum Betrieb von Epoch erforderlichen Dienstleister weitergegeben, etwa einen E-Mail-Anbieter für Bestätigungsnachrichten, und nur soweit dies zur Bereitstellung des Dienstes nötig oder gesetzlich vorgeschrieben ist.",
      ],
    },
    {
      heading: "Aufbewahrung und Löschung von Daten",
      body: [
        "Du kannst dein Konto jederzeit in den Einstellungen löschen. Das Löschen deines Kontos entfernt dauerhaft dein Profil, deine API-Schlüssel, deine Heartbeats und deine aggregierten Statistiken.",
      ],
    },
    {
      heading: "Export deiner Daten",
      body: [
        "Du kannst deine aggregierten Tracking-Daten jederzeit in den Einstellungen als JSON oder CSV exportieren.",
      ],
    },
    {
      heading: "Sicherheit",
      body: [
        "Passwörter werden mit bcrypt gehasht, Refresh-Tokens und API-Schlüssel werden nur als Hash gespeichert, Access-Tokens werden mit asymmetrischen Schlüsseln signiert und der Datenverkehr wird über verschlüsselte Verbindungen ausgeliefert.",
      ],
    },
    {
      heading: "Deine Rechte",
      body: [
        "Je nach Wohnort hast du möglicherweise das Recht, auf deine personenbezogenen Daten zuzugreifen, sie zu berichtigen, zu exportieren oder zu löschen. Das Dashboard, der Export und die Kontolöschung helfen dir, diese Rechte auszuüben; für alles Weitere kannst du den Betreiber dieser Epoch-Instanz kontaktieren.",
      ],
    },
    {
      heading: "Änderungen dieser Erklärung",
      body: [
        "Wir können diese Erklärung von Zeit zu Zeit aktualisieren. Wesentliche Änderungen werden durch eine Aktualisierung des oben angezeigten Datums kenntlich gemacht.",
      ],
    },
    {
      heading: "Kontakt",
      body: [
        "Wenn du Fragen zu dieser Erklärung hast, kontaktiere bitte den Betreiber dieser Epoch-Instanz.",
      ],
    },
  ],
};

const termsEn: LegalDoc = {
  title: "Terms of Service",
  updated: UPDATED,
  intro:
    "These Terms of Service govern your use of Epoch, a tool for tracking the time you spend writing code. By creating an account or using Epoch, you agree to these terms.",
  disclaimer: "This document is a general template and not legal advice.",
  sections: [
    {
      heading: "The service",
      body: [
        "Epoch lets you record coding activity from your editor, view personal statistics, and optionally appear on an anonymous leaderboard. Features may change over time.",
      ],
    },
    {
      heading: "Your account",
      body: [
        "You must provide a valid email address and keep your login credentials confidential. You are responsible for the activity that happens under your account.",
      ],
    },
    {
      heading: "API keys",
      body: [
        "API keys let your editor send heartbeats on your behalf. Keep them secret. You can revoke a key at any time, and you are responsible for activity performed with your keys.",
      ],
    },
    {
      heading: "Acceptable use",
      body: [
        "You agree not to misuse Epoch, including attempting to disrupt the service, bypassing rate limits, accessing other users' data, or using Epoch for unlawful purposes.",
      ],
    },
    {
      heading: "Your data",
      body: [
        "You retain ownership of the activity data you send to Epoch. You grant the operator permission to process and store it for the purpose of providing the service.",
      ],
    },
    {
      heading: "Availability and changes",
      body: [
        "Epoch is provided as is and as available, without warranties of any kind. We may modify, suspend, or discontinue features at any time.",
      ],
    },
    {
      heading: "Limitation of liability",
      body: [
        "To the maximum extent permitted by law, the operator is not liable for any indirect, incidental, or consequential damages, or for loss of data, arising from your use of Epoch.",
      ],
    },
    {
      heading: "Termination",
      body: [
        "You may stop using Epoch and delete your account at any time. We may suspend or terminate accounts that violate these terms.",
      ],
    },
    {
      heading: "Changes to these terms",
      body: [
        "We may update these terms from time to time. Continued use after changes take effect constitutes acceptance of the updated terms.",
      ],
    },
    {
      heading: "Contact",
      body: [
        "Questions about these terms can be directed to the operator of this Epoch instance.",
      ],
    },
  ],
};

const termsDe: LegalDoc = {
  title: "Nutzungsbedingungen",
  updated: UPDATED,
  intro:
    "Diese Nutzungsbedingungen regeln deine Nutzung von Epoch, einem Werkzeug zur Erfassung der Zeit, die du mit Programmieren verbringst. Indem du ein Konto erstellst oder Epoch nutzt, stimmst du diesen Bedingungen zu.",
  disclaimer: "Dieses Dokument ist eine allgemeine Vorlage und keine Rechtsberatung.",
  sections: [
    {
      heading: "Der Dienst",
      body: [
        "Mit Epoch kannst du Programmieraktivität aus deinem Editor aufzeichnen, persönliche Statistiken einsehen und optional auf einer anonymen Bestenliste erscheinen. Funktionen können sich im Laufe der Zeit ändern.",
      ],
    },
    {
      heading: "Dein Konto",
      body: [
        "Du musst eine gültige E-Mail-Adresse angeben und deine Anmeldedaten vertraulich behandeln. Du bist für die Aktivitäten verantwortlich, die unter deinem Konto stattfinden.",
      ],
    },
    {
      heading: "API-Schlüssel",
      body: [
        "Mit API-Schlüsseln kann dein Editor in deinem Namen Heartbeats senden. Halte sie geheim. Du kannst einen Schlüssel jederzeit widerrufen und bist für die mit deinen Schlüsseln durchgeführten Aktivitäten verantwortlich.",
      ],
    },
    {
      heading: "Zulässige Nutzung",
      body: [
        "Du verpflichtest dich, Epoch nicht zu missbrauchen, einschliesslich des Versuchs, den Dienst zu stören, Ratenbegrenzungen zu umgehen, auf Daten anderer Nutzer zuzugreifen oder Epoch für rechtswidrige Zwecke zu verwenden.",
      ],
    },
    {
      heading: "Deine Daten",
      body: [
        "Du behältst das Eigentum an den Aktivitätsdaten, die du an Epoch sendest. Du erteilst dem Betreiber die Erlaubnis, sie zum Zweck der Bereitstellung des Dienstes zu verarbeiten und zu speichern.",
      ],
    },
    {
      heading: "Verfügbarkeit und Änderungen",
      body: [
        "Epoch wird ohne jegliche Gewährleistung im vorliegenden und verfügbaren Zustand bereitgestellt. Wir können Funktionen jederzeit ändern, aussetzen oder einstellen.",
      ],
    },
    {
      heading: "Haftungsbeschränkung",
      body: [
        "Soweit gesetzlich zulässig, haftet der Betreiber nicht für indirekte, zufällige oder Folgeschäden oder für Datenverluste, die aus deiner Nutzung von Epoch entstehen.",
      ],
    },
    {
      heading: "Beendigung",
      body: [
        "Du kannst die Nutzung von Epoch jederzeit beenden und dein Konto löschen. Wir können Konten, die gegen diese Bedingungen verstossen, aussetzen oder kündigen.",
      ],
    },
    {
      heading: "Änderungen dieser Bedingungen",
      body: [
        "Wir können diese Bedingungen von Zeit zu Zeit aktualisieren. Die fortgesetzte Nutzung nach Inkrafttreten der Änderungen gilt als Annahme der aktualisierten Bedingungen.",
      ],
    },
    {
      heading: "Kontakt",
      body: [
        "Fragen zu diesen Bedingungen können an den Betreiber dieser Epoch-Instanz gerichtet werden.",
      ],
    },
  ],
};

export function getPrivacy(locale: string): LegalDoc {
  return locale === "de" ? privacyDe : privacyEn;
}

export function getTerms(locale: string): LegalDoc {
  return locale === "de" ? termsDe : termsEn;
}
