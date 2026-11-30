import { Paper, Box } from '@mui/material';
import ChangePasswordForm from '../ChangePasswordForm'

export default function Login() {
    //TODO: not centered correctly from the box
    return (
        <Box sx={{ display: 'flex', justifyContent: 'center', mt: 8 }}>
            <Paper elevation={3} sx={{ p: 4, width: '100%', maxWidth: 450, borderRadius: 3 }}>
                <ChangePasswordForm />
            </Paper>
        </Box>
    );
}
