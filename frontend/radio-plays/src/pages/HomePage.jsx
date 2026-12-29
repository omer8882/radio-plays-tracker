import React from 'react';
import { Box } from '@mui/material';
import SearchAround from '../components/SearchAround/SearchAround';
import LastPlays from '../components/LastPlays/LastPlays';
import TopHitsPreview from '../components/TopHits';
import PageMeta from '../components/PageMeta';

/**
 * Two equal columns on desktop that share a top edge, stacking on mobile.
 * Replaces a space-around flex row where one column was capped at 600px and the
 * other was uncapped, so they sat at different widths and vertical offsets.
 */
const HomePage = () => (
  <Box sx={{ display: 'flex', flexDirection: 'column', gap: 3 }}>
    <PageMeta
      description="איזה שיר הושמע עכשיו ברדיו? כל השירים לפי תחנה ושעה: גלגלצ, אקו 99, 100FM, כאן 88, גל&quot;צ ועוד."
      path="/"
    />
    <Box component="h1" sx={{ position: 'absolute', width: '1px', height: '1px', m: 0, overflow: 'hidden', clipPath: 'inset(50%)', whiteSpace: 'nowrap' }}>מה הושמע ברדיו</Box>
    <SearchAround />

    <Box
      aria-label="Last played on stations"
      sx={{
        display: 'grid',
        gridTemplateColumns: { xs: '1fr', md: 'minmax(0, 1fr) minmax(0, 1fr)' },
        gap: 3,
        alignItems: 'start'
      }}
    >
      <LastPlays />
      <TopHitsPreview />
    </Box>
  </Box>
);

export default HomePage;
