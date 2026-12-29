import React from 'react';
import { Box, Link, Typography } from '@mui/material';
import { Link as RouterLink } from 'react-router';

const Footer = () => (
  <Box
    component="footer"
    dir="rtl"
    sx={{
      display: 'flex',
      flexWrap: 'wrap',
      justifyContent: 'center',
      columnGap: 2,
      px: 2,
      py: 2,
      borderTop: '1px solid',
      borderColor: 'app.hairline'
    }}
  >
    {/* The router keeps the scroll position, which here is the page bottom. */}
    <Link
      component={RouterLink}
      to="/privacy"
      onClick={() => window.scrollTo(0, 0)}
      variant="body2"
      color="text.primary"
    >
      מדיניות פרטיות
    </Link>
    <Typography variant="body2" color="text.secondary">
      פרטי השירים והעטיפות: Spotify
    </Typography>
  </Box>
);

export default Footer;
