import Grid from '@mui/material/Grid';
import { Button, TextField } from '@mui/material';
import { Controller, useForm, type SubmitHandler } from 'react-hook-form';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod'

const forgotPasswordSchema = z.object({
    email: z.email('Enter a valid email address').or(z.literal('')),
});

type ForgotPasswordRequest = z.infer<typeof forgotPasswordSchema>;

export default function UserNamePasswordForm() {
    const {
        handleSubmit,
        control,
        formState: { errors },
    } = useForm<ForgotPasswordRequest>({
        resolver: zodResolver(forgotPasswordSchema),
        defaultValues: {
            email: ''
        },
    });

    const onSubmit: SubmitHandler<ForgotPasswordRequest> = (data) => {
        console.log(data);
    };

    return (
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} sx={{ maxWidth: 400, mx: 'auto', mt: 4 }}>
                <Grid size={{ xs: 12 }}>
                    <Controller
                        name="email"
                        control={control}
                        render={({ field }) => <TextField {...field} fullWidth label="Enter Email" variant="standard" error={!!errors.email} helperText={errors.email?.message} />}
                    />
                </Grid>
                <Grid size={{ xs: 12 }}>
                    <Button fullWidth variant="contained" type="submit" sx={{ mt: 2 }}>
                        Ship it
                    </Button>
                </Grid>
            </Grid>
        </form>
    );
}
