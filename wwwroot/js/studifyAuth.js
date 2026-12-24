window.studifyAuth = {
    postJson: async function (url, payload) {
        try {
            const response = await fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Accept': 'application/json'
                },
                credentials: 'same-origin',
                body: payload ? JSON.stringify(payload) : null
            });

            const text = await response.text();
            let data = null;
            if (text) {
                try {
                    data = JSON.parse(text);
                } catch {
                    data = null;
                }
            }

            if (response.ok) {
                return {
                    ok: true,
                    status: response.status,
                    role: data?.user?.role ?? null,
                    message: data?.message ?? null,
                    needsEmailVerification: false,
                    alreadyVerified: false,
                    email: data?.user?.email ?? null
                };
            }

            let errorMessage = data?.detail || data?.message || data?.title || 'Request failed. Please check your details.';
            if (data?.errors) {
                const firstKey = Object.keys(data.errors)[0];
                if (firstKey && Array.isArray(data.errors[firstKey]) && data.errors[firstKey].length > 0) {
                    errorMessage = data.errors[firstKey][0];
                }
            }

            return {
                ok: false,
                status: response.status,
                role: null,
                message: errorMessage,
                needsEmailVerification: response.status === 403 && errorMessage.toLowerCase().includes('verify your email'),
                alreadyVerified: false,
                email: null
            };
        } catch {
            return {
                ok: false,
                status: 0,
                role: null,
                message: 'Network error. Please try again.',
                needsEmailVerification: false,
                alreadyVerified: false,
                email: null
            };
        }
    }
};

window.studifyFirebase = (() => {
    let sdkPromise = null;

    async function loadSdk() {
        if (!sdkPromise) {
            sdkPromise = Promise.all([
                import('https://www.gstatic.com/firebasejs/11.3.1/firebase-app.js'),
                import('https://www.gstatic.com/firebasejs/11.3.1/firebase-auth.js')
            ]).then(([appMod, authMod]) => ({ appMod, authMod }));
        }
        return sdkPromise;
    }

    async function getAuthInstance(config) {
        if (!config || !config.apiKey || !config.authDomain || !config.projectId || !config.appId) {
            throw new Error('Firebase configuration is missing or incomplete.');
        }

        const { appMod, authMod } = await loadSdk();
        const app = appMod.getApps().length > 0 ? appMod.getApp() : appMod.initializeApp(config);
        const auth = authMod.getAuth(app);
        return { auth, authMod };
    }

    function mapError(err) {
        const code = err?.code || '';
        switch (code) {
            case 'auth/invalid-credential':
            case 'auth/invalid-login-credentials':
            case 'auth/wrong-password':
            case 'auth/user-not-found':
                return 'Invalid email or password. Please double-check your credentials.';
            case 'auth/invalid-email':
            case 'auth/missing-email':
                return 'Please enter a valid email address.';
            case 'auth/missing-password':
                return 'Please enter your password.';
            case 'auth/email-already-in-use':
                return 'An account with this email address already exists. Try signing in or using Google Sign-In.';
            case 'auth/weak-password':
            case 'auth/password-does-not-meet-requirements':
                return 'Password must be at least 8 characters and include uppercase, lowercase, a number, and a special character.';
            case 'auth/too-many-requests':
                return 'Too many attempts detected. Please wait a moment before trying again.';
            case 'auth/popup-closed-by-user':
                return 'Google sign-in popup was closed before completing.';
            case 'auth/popup-blocked':
                return 'Your browser blocked the Google sign-in popup. Please allow popups for this site and try again.';
            case 'auth/cancelled-popup-request':
                return 'Another sign-in popup is already open.';
            case 'auth/account-exists-with-different-credential':
                return 'An account already exists with this email using a different sign-in method.';
            case 'auth/user-disabled':
                return 'This account has been deactivated. Please contact support.';
            case 'auth/network-request-failed':
                return 'Network error while reaching Firebase Authentication. Check your internet connection.';
            case 'auth/requires-recent-login':
                return 'For security, please sign out and sign in again before changing your password.';
            case 'auth/expired-action-code':
            case 'auth/invalid-action-code':
                return 'This password reset link has expired or already been used. Please request a new one.';
            default:
                return err?.message || 'Authentication failed. Please try again.';
        }
    }

    function validateLoginInput(email, password) {
        const trimmedEmail = (email || '').trim();
        if (!trimmedEmail || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(trimmedEmail)) {
            return 'Please enter a valid email address.';
        }
        if (!password) {
            return 'Password is required.';
        }
        if (!password.trim()) {
            return 'Password cannot be blank or spaces only.';
        }
        if (password.length < 6) {
            return 'Password must be at least 6 characters.';
        }
        if (password.length > 100) {
            return 'Password cannot exceed 100 characters.';
        }
        return null;
    }

    function validateStrongPassword(password, email) {
        if (!password) {
            return 'Password is required.';
        }
        if (!password.trim()) {
            return 'Password cannot be blank or spaces only.';
        }
        if (/\s/.test(password)) {
            return 'Password cannot contain spaces.';
        }
        if (password.length > 100) {
            return 'Password cannot exceed 100 characters.';
        }

        const missing = [];
        if (password.length < 8) missing.push('at least 8 characters');
        if (!/[A-Z]/.test(password)) missing.push('an uppercase letter (A-Z)');
        if (!/[a-z]/.test(password)) missing.push('a lowercase letter (a-z)');
        if (!/[0-9]/.test(password)) missing.push('a number (0-9)');
        if (!/[^A-Za-z0-9\s]/.test(password)) missing.push('a special character (!@#$%^&*)');

        if (missing.length === 1) {
            return `Password must contain ${missing[0]}.`;
        }
        if (missing.length > 1) {
            const last = missing.pop();
            return `Password must contain ${missing.join(', ')} and ${last}.`;
        }

        const trimmedEmail = (email || '').trim();
        if (trimmedEmail && password.toLowerCase().includes(trimmedEmail.toLowerCase())) {
            return 'Password cannot contain your email address.';
        }

        return null;
    }

    function failResult(message, extra = {}) {
        return {
            ok: false,
            status: 400,
            role: null,
            message,
            needsEmailVerification: false,
            alreadyVerified: false,
            email: null,
            ...extra
        };
    }

    return {
        signInWithGoogle: async function (config, rememberMe) {
            try {
                const { auth, authMod } = await getAuthInstance(config);
                await authMod.setPersistence(
                    auth,
                    rememberMe ? authMod.browserLocalPersistence : authMod.browserSessionPersistence
                );

                const provider = new authMod.GoogleAuthProvider();
                provider.setCustomParameters({ prompt: 'select_account' });

                const cred = await authMod.signInWithPopup(auth, provider);
                const idToken = await cred.user.getIdToken(true);

                const res = await window.studifyAuth.postJson('/api/auth/firebase', {
                    idToken,
                    rememberMe: !!rememberMe,
                    fullName: cred.user.displayName || null
                });

                if (!res.ok) {
                    await authMod.signOut(auth);
                }
                return res;
            } catch (err) {
                return failResult(mapError(err));
            }
        },

        signInWithEmail: async function (config, email, password, rememberMe) {
            const validationError = validateLoginInput(email, password);
            if (validationError) {
                return failResult(validationError);
            }

            try {
                const { auth, authMod } = await getAuthInstance(config);
                await authMod.setPersistence(
                    auth,
                    rememberMe ? authMod.browserLocalPersistence : authMod.browserSessionPersistence
                );

                const cred = await authMod.signInWithEmailAndPassword(auth, (email || '').trim(), password || '');
                await cred.user.reload();

                if (!cred.user.emailVerified) {
                    const pendingEmail = cred.user.email || (email || '').trim();
                    await authMod.signOut(auth);
                    return failResult(
                        'Please verify your email address using the link sent to your inbox before signing in.',
                        { status: 403, needsEmailVerification: true, email: pendingEmail }
                    );
                }

                const idToken = await cred.user.getIdToken(true);
                const res = await window.studifyAuth.postJson('/api/auth/firebase', {
                    idToken,
                    rememberMe: !!rememberMe,
                    fullName: cred.user.displayName || null
                });

                if (!res.ok) {
                    await authMod.signOut(auth);
                }
                return res;
            } catch (err) {
                return failResult(mapError(err));
            }
        },

        registerWithEmail: async function (config, payload) {
            const trimmedEmail = (payload?.email || '').trim();
            const trimmedName = (payload?.fullName || '').trim();
            const password = payload?.password || '';

            if (!trimmedName) {
                return failResult('Full Name is required.');
            }
            if (!trimmedEmail || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(trimmedEmail)) {
                return failResult('Please enter a valid email address.');
            }
            const passwordError = validateStrongPassword(password, trimmedEmail);
            if (passwordError) {
                return failResult(passwordError);
            }
            if (payload?.confirmPassword !== undefined && password !== payload.confirmPassword) {
                return failResult('Passwords do not match.');
            }

            try {
                const { auth, authMod } = await getAuthInstance(config);

                const cred = await authMod.createUserWithEmailAndPassword(auth, trimmedEmail, payload?.password || '');

                if (trimmedName) {
                    await authMod.updateProfile(cred.user, { displayName: trimmedName });
                }

                await authMod.sendEmailVerification(cred.user, {
                    url: `${window.location.origin}/login`
                });

                const idToken = await cred.user.getIdToken(true);
                const profileRes = await window.studifyAuth.postJson('/api/auth/firebase-register-profile', {
                    idToken,
                    fullName: trimmedName || null,
                    country: payload?.country || null,
                    currentDegreeLevel: payload?.currentDegreeLevel || null,
                    fieldOfStudy: payload?.fieldOfStudy || null,
                    receiveNewScholarshipAlerts: payload?.receiveNewScholarshipAlerts ?? true
                });

                await authMod.signOut(auth);

                if (!profileRes.ok) {
                    return profileRes;
                }

                return {
                    ok: true,
                    status: 200,
                    role: null,
                    needsEmailVerification: true,
                    alreadyVerified: false,
                    email: cred.user.email || trimmedEmail,
                    message: 'Account created! We sent a verification link to your email. Please verify before signing in.'
                };
            } catch (err) {
                return failResult(mapError(err));
            }
        },

        resendVerification: async function (config, email, password) {
            try {
                const { auth, authMod } = await getAuthInstance(config);
                const cred = await authMod.signInWithEmailAndPassword(auth, (email || '').trim(), password || '');
                await cred.user.reload();

                if (cred.user.emailVerified) {
                    await authMod.signOut(auth);
                    return {
                        ok: true,
                        status: 200,
                        role: null,
                        needsEmailVerification: false,
                        alreadyVerified: true,
                        email: cred.user.email,
                        message: 'Your email is already verified! You can sign in right now.'
                    };
                }

                await authMod.sendEmailVerification(cred.user, {
                    url: `${window.location.origin}/login`
                });
                const verifiedEmail = cred.user.email;
                await authMod.signOut(auth);

                return {
                    ok: true,
                    status: 200,
                    role: null,
                    needsEmailVerification: true,
                    alreadyVerified: false,
                    email: verifiedEmail,
                    message: 'Verification email resent. Please check your inbox and spam folder.'
                };
            } catch (err) {
                return failResult(mapError(err));
            }
        },

        sendPasswordReset: async function (config, email) {
            try {
                const { auth, authMod } = await getAuthInstance(config);
                await authMod.sendPasswordResetEmail(auth, (email || '').trim(), {
                    url: `${window.location.origin}/login`
                });
                return {
                    ok: true,
                    status: 200,
                    role: null,
                    needsEmailVerification: false,
                    alreadyVerified: false,
                    email: (email || '').trim(),
                    message: 'If an active email account exists for that address, a password reset link has been sent.'
                };
            } catch (err) {
                if (err?.code === 'auth/user-not-found') {
                    return {
                        ok: true,
                        status: 200,
                        role: null,
                        needsEmailVerification: false,
                        alreadyVerified: false,
                        email: (email || '').trim(),
                        message: 'If an active email account exists for that address, a password reset link has been sent.'
                    };
                }
                return failResult(mapError(err));
            }
        },

        confirmPasswordReset: async function (config, oobCode, newPassword) {
            const passwordError = validateStrongPassword(newPassword, null);
            if (passwordError) {
                return failResult(passwordError);
            }

            try {
                const { auth, authMod } = await getAuthInstance(config);
                await authMod.confirmPasswordReset(auth, (oobCode || '').trim(), newPassword || '');
                return {
                    ok: true,
                    status: 200,
                    role: null,
                    needsEmailVerification: false,
                    alreadyVerified: false,
                    email: null,
                    message: 'Your password has been updated. You can now sign in with your new password.'
                };
            } catch (err) {
                return failResult(mapError(err));
            }
        },

        changePassword: async function (config, currentPassword, newPassword) {
            if (!currentPassword) {
                return failResult('Current Password is required.');
            }
            if (currentPassword === newPassword) {
                return failResult('New password must be different from your current password.');
            }
            const passwordError = validateStrongPassword(newPassword, null);
            if (passwordError) {
                return failResult(passwordError);
            }

            try {
                const { auth, authMod } = await getAuthInstance(config);
                const user = auth.currentUser;
                if (!user || !user.email) {
                    return failResult('Your browser sign-in session is not active for password updates. Sign out and back in, or use "Send Password Reset Email".');
                }

                const credential = authMod.EmailAuthProvider.credential(user.email, currentPassword || '');
                await authMod.reauthenticateWithCredential(user, credential);
                await authMod.updatePassword(user, newPassword || '');

                return {
                    ok: true,
                    status: 200,
                    role: null,
                    needsEmailVerification: false,
                    alreadyVerified: false,
                    email: user.email,
                    message: 'Your Firebase password has been updated successfully.'
                };
            } catch (err) {
                return failResult(mapError(err));
            }
        },

        signOut: async function (config) {
            try {
                if (config && config.apiKey) {
                    const { auth, authMod } = await getAuthInstance(config);
                    await authMod.signOut(auth);
                }
            } catch {
                // Always proceed to clear the server authentication cookie
            }
            return await window.studifyAuth.postJson('/api/auth/logout', null);
        }
    };
})();

window.studifyScrollTo = function (elementId) {
    if (!elementId) return;
    requestAnimationFrame(() => {
        const el = document.getElementById(elementId);
        if (el) {
            el.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    });
};
