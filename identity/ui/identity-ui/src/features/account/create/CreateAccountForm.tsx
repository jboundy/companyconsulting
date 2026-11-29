import Grid from '@mui/material/Grid';
import { Button, TextField } from '@mui/material';
import { Controller, useForm, type SubmitHandler } from 'react-hook-form';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';

const createAccountSchema = z.object({
    username: z.string().min(1, 'Username is required'),
    password: z.string().min(8, 'Password must be at least 8 characters'),
    email: z.string().email('Enter a valid email address').or(z.literal('')),
    phoneNumber: z
        .string()
        .refine(
            (val) => val === '' || val.replace(/\D/g, '').length === 10,
            'Phone number must be 10 digits'
        ),
});

type CreateAccountRequest = z.infer<typeof createAccountSchema>;

export default function UserNamePasswordForm() {
    const {
        handleSubmit,
        control,
        formState: { errors },
    } = useForm<CreateAccountRequest>({
        resolver: zodResolver(createAccountSchema),
        defaultValues: {
            username: '',
            password: '',
            email: '',
            phoneNumber: ''
        },
    });

    function formatPhoneNumber(value: string): string {
        const digits = value.replace(/\D/g, '').slice(0, 10);

        if (digits.length === 0) return '';
        if (digits.length <= 3) return `(${digits}`;
        if (digits.length <= 6) return `(${digits.slice(0, 3)}) ${digits.slice(3)}`;
        return `(${digits.slice(0, 3)}) ${digits.slice(3, 6)}-${digits.slice(6)}`;
    }

    const onSubmit: SubmitHandler<CreateAccountRequest> = (data) => {
        console.log(data);
    };

    return (
        <form onSubmit={handleSubmit(onSubmit)}>
            <Grid container spacing={2} sx={{ maxWidth: 400, mx: 'auto', mt: 4 }}>
                <Grid size={{ xs: 12 }}>
                    <Controller
                        name="username"
                        control={control}
                        render={({ field }) => <TextField {...field} fullWidth label="Username" variant="standard" error={!!errors.username} helperText={errors.username?.message} />}
                    />
                </Grid>
                <Grid size={{ xs: 12 }}>
                    <Controller
                        name="password"
                        control={control}
                        render={({ field }) => <TextField {...field} fullWidth label="Password" variant="standard" type="password" error={!!errors.password} helperText={errors.password?.message} />}
                    />
                </Grid>
                <Grid size={{ xs: 12 }}>
                    <Controller
                        name="email"
                        control={control}
                        render={({ field }) => <TextField {...field} fullWidth label="Email" variant="standard" error={!!errors.email} helperText={errors.email?.message} />}
                    />
                </Grid>
                <Grid size={{ xs: 12 }}>
                    <Controller
                        name="phoneNumber"
                        control={control}
                        render={({ field }) => (
                            <TextField
                                {...field}
                                onChange={(e) => field.onChange(formatPhoneNumber(e.target.value))}
                                fullWidth
                                label="Phone Number"
                                variant="standard"
                                type="tel"
                                placeholder="(555) 555-5555"
                                slotProps={{
                                    htmlInput: {
                                        inputMode: 'numeric',
                                        maxLength: 14,
                                    },
                                }}
                                error={!!errors.phoneNumber}
                                helperText={errors.phoneNumber?.message}
                            />
                        )}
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
