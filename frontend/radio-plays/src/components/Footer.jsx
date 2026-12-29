import React from 'react';
import { Box, Link, Typography } from '@mui/material';
import { Link as RouterLink } from 'react-router';
import { STATIONS } from '../constants/stations';
import { stationPath } from '../utils/links';

// The router keeps the scroll position, which from the footer is the page bottom.
const FooterLink = ({ to, children }) => (
  <Link
    component={RouterLink}
    to={to}
    onClick={() => window.scrollTo(0, 0)}
    variant="body2"
    color="text.primary"
    sx={{ py: 0.5 }}
  >
    {children}
  </Link>
);

const rowSx = { display: 'flex', flexWrap: 'wrap', justifyContent: 'center', alignItems: 'center', columnGap: 2 };

const Footer = () => (
  <Box
    component="footer"
    dir="rtl"
    sx={{ px: 2, py: 2, borderTop: '1px solid', borderColor: 'app.hairline' }}
  >
    {/* On every page, so visitors and search engines can always reach each station. */}
    <Box component="nav" aria-label="תחנות" sx={rowSx}>
      {STATIONS.map(({ name, inLabel }) => (
        <FooterLink key={name} to={stationPath(name)}>מה הושמע {inLabel}</FooterLink>
      ))}
    </Box>
    <Box sx={{ ...rowSx, mt: 1 }}>
      <FooterLink to="/contact">צרו קשר</FooterLink>
      <FooterLink to="/privacy">מדיניות פרטיות</FooterLink>
      <Typography variant="body2" color="text.secondary">פרטי השירים והעטיפות: Spotify</Typography>
    </Box>
  </Box>
);

export default Footer;
