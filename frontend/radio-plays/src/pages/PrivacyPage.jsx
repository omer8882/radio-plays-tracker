import React from 'react';
import { Alert, Box, Link, Paper, Typography } from '@mui/material';
import PageMeta from '../components/PageMeta';
import { CONTACT_EMAIL, OPERATOR_NAME } from '../constants/site';

const UPDATED = '29.12.2026';

const Section = ({ title, children }) => (
  <Box component="section" sx={{ mt: 3 }}>
    <Typography variant="h6" component="h2" sx={{ mb: 0.5 }}>{title}</Typography>
    {children}
  </Box>
);

const Bullets = ({ items }) => (
  <Box component="ul" sx={{ my: 0.5, paddingInlineStart: 3 }}>
    {items.map((item, index) => (
      <Typography component="li" key={index} sx={{ mb: 0.5 }}>{item}</Typography>
    ))}
  </Box>
);

const External = ({ href, children }) => (
  <Link href={href} target="_blank" rel="noopener noreferrer" underline="always">{children}</Link>
);

/**
 * Every statement here describes what the code and hosting really do. Adding an
 * analytics tool, cookies, ads, accounts or a new third-party host means updating
 * this page (and UPDATED) in the same change.
 */
const PrivacyPage = () => (
  <Paper dir="rtl" sx={{ p: { xs: 2, sm: 4 }, maxWidth: 760, mx: 'auto' }}>
    <PageMeta
      title="מדיניות פרטיות"
      description="איזה מידע האתר מה הושמע ברדיו אוסף, ואיזה לא."
      path="/privacy"
    />

    <Typography variant="h4" component="h1">מדיניות פרטיות</Typography>
    <Typography variant="body2" color="text.secondary">עודכן ב-{UPDATED}</Typography>

    {(!OPERATOR_NAME || !CONTACT_EMAIL) && (
      <Alert severity="error" sx={{ mt: 2 }}>
        טיוטה: חסרים שם המפעיל וכתובת ליצירת קשר (src/constants/site.js). אין לפרסם כך.
      </Alert>
    )}

    <Section title="בקצרה">
      <Bullets
        items={[
          'אפשר להשתמש באתר בלי להירשם ובלי למסור פרטים.',
          'האתר לא שומר עוגיות (cookies) בדפדפן שלך, ואין בו פרסומות.',
          'אנחנו סופרים שימוש באתר בסיכומים יומיים, בלי לזהות מי השתמש.',
          'אנחנו לא מוכרים מידע על מבקרים.'
        ]}
      />
    </Section>

    <Section title="מי מפעיל את האתר">
      <Typography>
        האתר מופעל על ידי {OPERATOR_NAME || '[שם המפעיל]'}. לכל שאלה או בקשה בנושא פרטיות:{' '}
        {CONTACT_EMAIL
          ? <Link href={`mailto:${CONTACT_EMAIL}`} underline="always">{CONTACT_EMAIL}</Link>
          : '[כתובת מייל]'}
      </Typography>
    </Section>

    <Section title="איך אנחנו מודדים שימוש">
      <Typography>כדי להבין מה שימושי באתר ולשפר אותו, אנחנו משתמשים בשני כלים:</Typography>
      <Bullets
        items={[
          'מונים שלנו: כמה פעמים ביום נפתח כל סוג עמוד, נפתח שיר, נעשה חיפוש לפי שעה, נבחרה תוצאת חיפוש או נלחץ קישור לשירות מוזיקה. נשמר רק המספר הכולל, בלי כתובת IP, בלי מזהה ובלי מה שהוקלד בחיפוש.',
          <>
            Cloudflare Web Analytics: נתונים מצטברים על כניסות, כמו העמוד שנצפה, האתר שממנו הגיעו,
            המדינה, סוג המכשיר והדפדפן ומהירות הטעינה. לפי Cloudflare, הכלי לא משתמש בעוגיות
            ולא מזהה מבקרים לפי כתובת IP או דפדפן.
          </>
        ]}
      />
    </Section>

    <Section title="מידע טכני שעובר בזמן הגלישה">
      <Typography>
        כמו בכל אתר, הדפדפן שלך שולח מידע טכני, כולל כתובת IP, לשרתים שמהם הוא טוען תוכן:
      </Typography>
      <Bullets
        items={[
          <>
            Cloudflare, שדרכה עוברת התעבורה לאתר לצורך אספקה ואבטחה. אם יזוהה חשד לתקיפה, היא
            עשויה להציג בדיקת אבטחה ולשמור לשם כך עוגייה הכרחית.{' '}
            <External href="https://www.cloudflare.com/privacypolicy/">מדיניות הפרטיות של Cloudflare</External>
          </>,
          <>
            Spotify, שמשרתיה נטענות תמונות העטיפות והאמנים.{' '}
            <External href="https://www.spotify.com/legal/privacy-policy/">מדיניות הפרטיות של Spotify</External>
          </>,
          'השרת שלנו, שרושם ביומן טכני את שעת הבקשה, העמוד ותוצאת הבקשה, בלי כתובת ה-IP שלך ובלי מה שחיפשת. היומן מוגבל בגודלו ונמחק מעצמו כשהוא מתמלא.'
        ]}
      />
      <Typography>השרתים של Cloudflare ושל Spotify עשויים להימצא מחוץ לישראל.</Typography>
    </Section>

    <Section title="קישורים לאתרים אחרים">
      <Typography>
        קישורים ל-Spotify, ל-Apple Music ול-YouTube מובילים לאתרים שלהם, ושם חלה מדיניות
        הפרטיות שלהם.
      </Typography>
    </Section>

    <Section title="הזכויות שלך">
      <Typography>
        אין חובה למסור לנו מידע כדי להשתמש באתר. החוק מקנה לך זכות לעיין במידע אישי ששמור עליך
        ולבקש לתקן אותו. אנחנו לא שומרים מידע שמאפשר לנו לזהות מבקרים, ולכן בדרך כלל לא יהיה
        לנו מידע כזה, אבל נענה לכל פנייה. אם פנית אלינו במייל, נשתמש בפרטים שלך רק כדי לענות.
      </Typography>
    </Section>

    <Section title="שינויים">
      <Typography>
        אם נתחיל לאסוף מידע נוסף או להציג פרסומות, נעדכן את העמוד הזה לפני כן, ונבקש הסכמה
        כשהיא נדרשת.
      </Typography>
    </Section>
  </Paper>
);

export default PrivacyPage;
