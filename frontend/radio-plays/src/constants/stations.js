import kanGimelLogo from '../assets/kan_gimel_logo.svg';
import fm102Logo from '../assets/102fm_logo.svg';
import eco99Logo from '../assets/eco99_logo.png';
import glglzLogo from '../assets/glglz_logo.png';
import fm100Logo from '../assets/100fm_logo.png';
import kan88Logo from '../assets/kan88_logo.png';
import fm103Logo from '../assets/103fm_logo.png';
import galatzLogo from '../assets/galatz_logo.png';

// Single source of truth for station identity.
// `inLabel` is the station name with the Hebrew preposition already attached,
// written out per station rather than derived. Hebrew names take the prefix
// directly ("בגלגלצ"); Latin and numeric names need a maqaf ("ב-100FM").
// Guessing that from the string would get it wrong often enough to matter.
export const STATION_INFO = {
  galatz: { name: 'galatz', displayName: 'גל"צ', inLabel: 'בגל"צ', logo: galatzLogo, bgColor: '#dbd944' },
  kan88: { name: 'kan88', displayName: 'כאן 88', inLabel: 'בכאן 88', logo: kan88Logo, bgColor: '#b38bae' },
  '100fm': { name: '100fm', displayName: '100FM', inLabel: 'ב-100FM', logo: fm100Logo, bgColor: '#cccc31' },
  eco99: { name: 'eco99', displayName: 'Eco 99FM', inLabel: 'ב-Eco 99FM', logo: eco99Logo, bgColor: '#BBDEFB' },
  glglz: { name: 'glglz', displayName: 'גלגלצ', inLabel: 'בגלגלצ', logo: glglzLogo, bgColor: '#D1C4E9' },
  kan_gimel: { name: 'kan_gimel', displayName: 'כאן גימל', inLabel: 'בכאן גימל', logo: kanGimelLogo, bgColor: '#E8E3DE' },
  '102fm': { name: '102fm', displayName: 'רדיו תל אביב', inLabel: 'ברדיו תל אביב', logo: fm102Logo, bgColor: '#DCE3F5' },
  '103fm': { name: '103fm', displayName: '103FM', inLabel: 'ב-103FM', logo: fm103Logo, bgColor: '#BFECEF' }
};

// Stations currently offered in the UI, in RTL reading order: the first entry
// renders rightmost in the station tab strip.
export const STATIONS = ['glglz', 'eco99', '100fm', 'kan88', 'galatz', 'kan_gimel', '102fm', '103fm'].map(
  (key) => STATION_INFO[key]
);

export const STATION_FILTER_OPTIONS = [
  { value: '', label: 'כל התחנות' },
  ...STATIONS.map(({ name, displayName }) => ({ value: name, label: displayName }))
];

export const STATION_LABEL_LOOKUP = Object.values(STATION_INFO).reduce((accumulator, station) => {
  accumulator[station.name] = station.displayName;
  accumulator[station.name.toLowerCase()] = station.displayName;
  return accumulator;
}, {});
