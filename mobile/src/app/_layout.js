import { StatusBar } from 'expo-status-bar';
import { AuthProvider } from '../context/AuthContext';
import AppNavigator from '../navigation/AppNavigator';
import { theme } from '../theme';

export default function RootLayout() {
  return (
    <AuthProvider>
      <StatusBar style="dark" backgroundColor={theme.colors.background} />
      <AppNavigator />
    </AuthProvider>
  );
}