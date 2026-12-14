import { StyleSheet, Text, View } from 'react-native';
import { theme } from '../theme';

export default function AiOrderScreen() {
  return (
    <View style={styles.container}>
      <Text style={styles.title}>AI Order</Text>
      <Text style={styles.subtitle}>Create and parse smart orders using AI.</Text>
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
    color: theme.colors.text,
    marginBottom: theme.spacing.xs,
  },
  subtitle: {
    fontSize: theme.fontSize.md,
    color: theme.colors.textMuted,
    textAlign: 'center',
  },
});