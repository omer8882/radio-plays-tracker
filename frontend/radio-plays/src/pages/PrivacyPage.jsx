import React from 'react';
import { Paper, Typography } from '@mui/material';
import PageMeta from '../components/PageMeta';

/**
 * Kept to the wording the owner chose. Every line must stay true, so adding
 * cookies, ads, accounts or another analytics tool means updating this page in
 * the same change.
 */
const PrivacyPage = () => (
  <Paper dir="rtl" sx={{ p: { xs: 2, sm: 4 }, maxWidth: 680, mx: 'auto', '& p': { mt: 1.5 } }}>
    <PageMeta title="מדיניות פרטיות" description="מדיניות הפרטיות של האתר מה הושמע ברדיו." path="/privacy" />

    <Typography variant="h4" component="h1">מדיניות פרטיות</Typography>

    <Typography>
      האתר לא דורש הרשמה ולא משתמש בעוגיות למעקב. אנחנו סופרים כניסות ופעולות באתר לצורך
      סטטיסטיקה ושיפור האתר, בלי לזהות מבקרים.
    </Typography>
    <Typography>
      מידע טכני, כמו כתובת IP, מועבר ל-Cloudflare לצורך אספקת האתר, אבטחתו ומדידת הכניסות.
    </Typography>
    <Typography>
      אין חובה למסור לנו מידע. אם פנית אלינו, נשתמש בפרטים שלך רק כדי לטפל בפנייה.
    </Typography>
  </Paper>
);

export default PrivacyPage;
