import { useState } from 'react';
import Drawer from '@mui/material/Drawer';
import Toolbar from '@mui/material/Toolbar';
import Box from '@mui/material/Box';
import List from '@mui/material/List';
import ListItemButton from '@mui/material/ListItemButton';
import ListItemText from '@mui/material/ListItemText';
import Collapse from '@mui/material/Collapse';
import ExpandLess from '@mui/icons-material/ExpandLess';
import ExpandMore from '@mui/icons-material/ExpandMore';
const drawerWidth = 240;

interface NavGroup {
  heading: string;
  path?: string;
  children?: { label: string; path: string }[];
}

const navGroups: NavGroup[] = [
  { heading: 'User Profile', path: '/dashboard' },
  {
    heading: 'Account',
    children: [
      { label: 'Create', path: '/account/createAccount' }
    ],
  },
];

interface LeftNavProps {
  open: boolean;
  activePath?: string;
  onNavigate?: (path: string) => void;
}

export default function LeftNav({ open, activePath, onNavigate }: LeftNavProps) {
  const [expanded, setExpanded] = useState<Record<string, boolean>>({});

  const toggleGroup = (heading: string) => {
    setExpanded((prev) => ({ ...prev, [heading]: !prev[heading] }));
  };

  return (
    <Drawer
      variant="persistent"
      open={open}
      sx={{
        width: drawerWidth,
        flexShrink: 0,
        [`& .MuiDrawer-paper`]: {
          width: drawerWidth,
          boxSizing: 'border-box',
        },
      }}
    >
      <Toolbar />
      <Box sx={{ overflow: 'auto' }}>
        <List component="nav">
          {navGroups.map((group) => {
            const hasChildren = Boolean(group.children?.length);
            const isOpen = !!expanded[group.heading];

            return (
              <Box key={group.heading}>
                <ListItemButton
                  selected={group.path ? activePath === group.path : false}
                  onClick={() =>
                    hasChildren
                      ? toggleGroup(group.heading)
                      : group.path && onNavigate?.(group.path)
                  }
                >
                  <ListItemText
                    primary={group.heading}
                    sx={{ fontWeight: 600 }}
                  />
                  {hasChildren && (isOpen ? <ExpandLess /> : <ExpandMore />)}
                </ListItemButton>

                {hasChildren && (
                  <Collapse in={isOpen} timeout="auto" unmountOnExit>
                    <List component="div" disablePadding>
                      {group.children!.map((child) => (
                        <ListItemButton
                          key={child.path}
                          selected={activePath === child.path}
                          onClick={() => onNavigate?.(child.path)}
                          sx={{ pl: 4 }}
                        >
                          <ListItemText primary={child.label} />
                        </ListItemButton>
                      ))}
                    </List>
                  </Collapse>
                )}
              </Box>
            );
          })}
        </List>
      </Box>
    </Drawer>
  );
}