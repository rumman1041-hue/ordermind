import { StyleSheet, Text, View } from 'react-native';
import { theme } from '../theme';

const STATUS_STYLES = {
  success: { bg: theme.colors.primaryLight, text: theme.colors.success },
  warning: { bg: '#FEF3C7', text: theme.colors.warning },
  danger: { bg: theme.colors.dangerBg, text: theme.colors.danger },
  neutral: { bg: '#F1F5F9', text: theme.colors.textMuted },
};

export default function Badge({ label, tone = 'neutral' }) {
  const palette = STATUS_STYLES[tone] || STATUS_STYLES.neutral;

  return (
    <View style={[styles.badge, { backgroundColor: palette.bg }]}>
      <Text style={[styles.text, { color: palette.text }]}>{label}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  badge: {
    alignSelf: 'flex-start',
    paddingHorizontal: theme.spacing.sm,
    paddingVertical: theme.spacing.xs,
    borderRadius: theme.radius.pill,
  },
  text: {
    fontSize: theme.fontSize.sm,
    fontWeight: '600',
  },
});