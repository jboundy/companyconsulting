import Grid from '@mui/material/Grid';
import { Button, TextField } from '@mui/material';
import { Controller, useForm, type SubmitHandler } from 'react-hook-form';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';

const changePasswordSchema = z.object({
    currentPassword: z.string().min(8, 'Password must be at least 8 characters'),
    newPassword: z.string().min(8, 'Password must be at least 8 characters')
});

type ChangePasswordRequest = z.infer<typeof changePasswordSchema>;

export default function UserNamePasswordForm() {
    const {
        handleSubmit,
        control,
        formState: { errors },
    } = useForm<ChangePasswordRequest>({
        resolver: zodResolver(changePasswordSchema),
        defaultValues: {
            currentPassword: '',
            newPassword: ''
        },
    });

    const onSubmit: SubmitHandler<ChangePasswordRequest> = (data) => {
        console.log(data);
    };

    return (
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} sx={{ maxWidth: 400, mx: 'auto', mt: 4 }}>
                <Grid size={{ xs: 12 }}>
                    <Controller
                        name="currentPassword"
                        control={control}
                        render={({ field }) => <TextField {...field} fullWidth label="Current Password" variant="standard" error={!!errors.currentPassword} helperText={errors.currentPassword?.message} />}
                    />
                </Grid>
                <Grid size={{ xs: 12 }}>
                    <Controller
                        name="newPassword"
                        control={control}
                        render={({ field }) => <TextField {...field} fullWidth label="New Password" variant="standard" type="password" error={!!errors.newPassword} helperText={errors.newPassword?.message} />}
                    />
                </Grid>
                <Grid size={{ xs: 12 }}>
                    <Button fullWidth variant="contained" type="submit" sx={{ mt: 2 }}>
                        Submit
                    </Button>
                </Grid>
            </Grid>
        </form>
    );
}
