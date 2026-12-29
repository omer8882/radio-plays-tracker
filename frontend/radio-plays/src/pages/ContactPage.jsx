import React from 'react';
import { Button, Link, Paper, Stack, Typography } from '@mui/material';
import LightbulbIcon from '@mui/icons-material/LightbulbOutlined';
import BugReportIcon from '@mui/icons-material/BugReportOutlined';
import MailIcon from '@mui/icons-material/MailOutlined';
import PageMeta from '../components/PageMeta';
import { CONTACT_EMAIL } from '../constants/site';

const TOPICS = [
  { label: 'יש לי רעיון לאתר', subject: 'רעיון לאתר', Icon: LightbulbIcon },
  { label: 'משהו לא עובד', subject: 'דיווח על תקלה', Icon: BugReportIcon },
  { label: 'משהו אחר', subject: 'פנייה מהאתר', Icon: MailIcon }
];

// Email links rather than a form: nothing to store, and no spam protection needed.
const ContactPage = () => (
  <Paper dir="rtl" sx={{ p: { xs: 2, sm: 4 }, maxWidth: 480, mx: 'auto' }}>
    <PageMeta
      title="צרו קשר"
      description="רעיון, תקלה או שאלה? כתבו לנו."
      path="/contact"
    />
    <Typography variant="h4" component="h1">צרו קשר</Typography>
    <Typography sx={{ mt: 1 }}>חסרה לכם תחנה? יש לכם רעיון? נשמח לשמוע.</Typography>
    <Stack spacing={1.5} sx={{ mt: 3 }}>
      {TOPICS.map(({ label, subject, Icon }) => (
        <Button
          key={subject}
          variant="outlined"
          startIcon={<Icon />}
          href={`mailto:${CONTACT_EMAIL}?subject=${encodeURIComponent(subject)}`}
          sx={{ minHeight: 48, justifyContent: 'flex-start' }}
        >
          {label}
        </Button>
      ))}
    </Stack>
    <Typography variant="body2" sx={{ mt: 3 }}>
      או ישירות למייל: <Link href={`mailto:${CONTACT_EMAIL}`} underline="always">{CONTACT_EMAIL}</Link>
    </Typography>
  </Paper>
);

export default ContactPage;
