import React from 'react';
import { Alert, Link, Paper, Typography } from '@mui/material';
import PageMeta from '../components/PageMeta';
import { CONTACT_EMAIL, OPERATOR_NAME } from '../constants/site';

/**
 * Deliberately short: what is collected and why, who receives it, that giving it
 * is voluntary, the right to see and correct it, and who to contact. Every line
 * must stay true, so adding cookies, ads, accounts, another analytics tool or
 * another third-party host means updating this page in the same change.
 */
const PrivacyPage = () => (
  <Paper dir="rtl" sx={{ p: { xs: 2, sm: 4 }, maxWidth: 680, mx: 'auto', '& p': { mt: 1.5 } }}>
    <PageMeta title="מדיניות פרטיות" description="מדיניות הפרטיות של האתר מה הושמע ברדיו." path="/privacy" />

    <Typography variant="h4" component="h1">מדיניות פרטיות</Typography>

    {!OPERATOR_NAME && (
      <Alert severity="error" sx={{ mt: 2 }}>טיוטה: חסר שם המפעיל. אין לפרסם כך.</Alert>
    )}

    <Typography>
      האתר לא דורש הרשמה ולא משתמש בעוגיות למעקב. אנחנו סופרים כניסות ופעולות באתר לצורך
      סטטיסטיקה ושיפור האתר, בלי לזהות מבקרים.
    </Typography>
    <Typography>
      מידע טכני, כמו כתובת IP, מועבר ל-Cloudflare לצורך אספקת האתר, אבטחתו ומדידת הכניסות,
      ול-Spotify לצורך טעינת התמונות.
    </Typography>
    <Typography>
      אין חובה למסור לנו מידע. אם פנית אלינו, נשתמש בפרטים שלך רק כדי לטפל בפנייה. אפשר לבקש
      לעיין במידע עליך או לתקן אותו.
    </Typography>
    <Typography>
      מפעיל האתר: {OPERATOR_NAME || '[שם המפעיל]'},{' '}
      <Link href={`mailto:${CONTACT_EMAIL}`} underline="always">{CONTACT_EMAIL}</Link>
    </Typography>
  </Paper>
);

export default PrivacyPage;
