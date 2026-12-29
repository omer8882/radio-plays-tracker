import React from 'react';
import { AppBar, Toolbar, Typography, Button, Box } from '@mui/material';
import RadioIcon from '@mui/icons-material/Radio';
import { Link as RouterLink, useLocation } from 'react-router';
import GlobalSearch from './GlobalSearch';

const NAV_ITEMS = [
  // Hidden on phones, where three tabs do not fit: the site name beside it is the same link.
  { to: '/', label: 'כל התחנות', hideOnPhone: true },
  { to: '/top-hits', label: 'להיטים' },
  { to: '/contact', label: 'צרו קשר' }
];

const TopToolbar = () => {
  const location = useLocation();

  const isActive = (path) => location.pathname === path;

  return (
    <AppBar
      position="sticky"
      elevation={0}
      sx={{
        backgroundColor: 'app.appBar',
        borderBottom: '1px solid',
        borderColor: 'app.hairline'
      }}
      dir="rtl"
    >
      <Toolbar variant="dense" sx={{ gap: 0.5, minHeight: 52, position: 'relative' }}>
        <Box
          component={RouterLink}
          to="/"
          sx={{
            display: 'flex',
            alignItems: 'center',
            gap: 1,
            color: '#FFFFFF',
            textDecoration: 'none',
            ml: { xs: 0.5, sm: 2 }
          }}
        >
          <RadioIcon fontSize="small" />
          <Typography
            variant="subtitle1"
            component="span"
            sx={{ fontWeight: 700, whiteSpace: 'nowrap', fontSize: { xs: '0.9rem', sm: '1rem' } }}
          >
            מה הושמע ברדיו
          </Typography>
        </Box>

        {NAV_ITEMS.map(({ to, label, hideOnPhone }) => {
          const active = isActive(to);
          return (
            <Button
              key={to}
              component={RouterLink}
              to={to}
              disableRipple={false}
              sx={{
                display: { xs: hideOnPhone ? 'none' : 'inline-flex', sm: 'inline-flex' },
                whiteSpace: 'nowrap',
                color: '#FFFFFF',
                fontWeight: active ? 700 : 500,
                borderRadius: 0,
                px: { xs: 0.5, sm: 1.5 },
                minWidth: 'auto',
                borderBottom: '2px solid',
                borderColor: active ? '#FFFFFF' : 'transparent',
                backgroundColor: active ? 'app.appBarActive' : 'transparent',
                '&:hover': {
                  backgroundColor: 'app.appBarActive'
                }
              }}
            >
              {label}
            </Button>
          );
        })}

        <Box sx={{ flexGrow: 1 }} />
        <GlobalSearch />
      </Toolbar>
    </AppBar>
  );
};

export default TopToolbar;
