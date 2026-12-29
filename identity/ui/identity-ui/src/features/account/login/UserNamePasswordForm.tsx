import { Button } from '@mui/material';
import { Google as GoogleIcon, Facebook as FacebookIcon } from '@mui/icons-material';
import { userManager } from '../../../api/apiClient';

export default function UserNamePasswordForm() {
  return (
    <div>
      <Button fullWidth variant="contained" onClick={() => void userManager.signinRedirect()}>
        Continue with OAuth Server
      </Button>
      <Button fullWidth variant="outlined" startIcon={<GoogleIcon />} onClick={() => void userManager.signinRedirect({ extraQueryParams: { kc_idp_hint: 'Google' } })}>
        Google
      </Button>
      <Button fullWidth variant="outlined" startIcon={<FacebookIcon />} onClick={() => void userManager.signinRedirect({ extraQueryParams: { kc_idp_hint: 'Facebook' } })}>
        Facebook
      </Button>
    </div>
  );
}