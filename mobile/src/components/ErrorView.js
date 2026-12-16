import { StyleSheet, Text, View } from 'react-native';
import { theme } from '../theme';
import Button from './Button';

export default function ErrorView({
  message = 'Kuch galat ho gaya hai. Dobara koshish karein.',
  onRetry,
}) {
  return (
    <View style={styles.container}>
      <Text style={styles.title}>Masla pesh aaya</Text>
      <Text style={styles.message}>{message}</Text>
      {onRetry ? (
        <Button
          title="Dobara koshish karein"
          onPress={onRetry}
          variant="danger"
          style={styles.button}
        />
      ) : null}
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
    padding: theme.spacing.lg,
    backgroundColor: theme.colors.background,
  },
  title: {
    fontSize: theme.fontSize.xl,
    fontWeight: '700',
    color: theme.colors.danger,
    marginBottom: theme.spacing.xs,
  },
  message: {
    fontSize: theme.fontSize.md,
    color: theme.colors.text,
    textAlign: 'center',
    marginBottom: theme.spacing.md,
  },
  button: {
    minWidth: 180,
  },
});