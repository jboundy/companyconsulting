import { Paper, Box } from '@mui/material';
import ForgotPasswordForm from '../ForgotPasswordForm'

export default function Login() {
    //TODO: not centered correctly from the box
    return (
        <Box sx={{ display: 'flex', justifyContent: 'center', mt: 8 }}>
            <Paper elevation={3} sx={{ p: 4, width: '100%', maxWidth: 450, borderRadius: 3 }}>
                <ForgotPasswordForm />
            </Paper>
        </Box>
    );
}
