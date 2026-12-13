// File: mobile/src/navigation/AppNavigator.js
// Stand-in until Momina's shared navigation exists.
// Home -> Products (list -> form -> stock in/out -> history)
//      -> Customers (list -> detail -> form)
//      -> Low stock (list -> restock / history)

import React from 'react';
import { createNativeStackNavigator } from '@react-navigation/native-stack';
import HomeScreen from '../screens/HomeScreen';
import ProductListScreen from '../screens/ProductListScreen';
import ProductFormScreen from '../screens/ProductFormScreen';
import StockScreen from '../screens/StockScreen';
import MovementsScreen from '../screens/MovementsScreen';
import LowStockScreen from '../screens/LowStockScreen';
import CustomerListScreen from '../screens/CustomerListScreen';
import CustomerDetailScreen from '../screens/CustomerDetailScreen';
import CustomerFormScreen from '../screens/CustomerFormScreen';
import { colors } from '../theme';

const Stack = createNativeStackNavigator();

export default function AppNavigator() {
  return (
    <Stack.Navigator
      initialRouteName="Home"
      screenOptions={{
        headerStyle: { backgroundColor: colors.primary },
        headerTintColor: colors.primaryText,
        headerTitleStyle: { fontWeight: '600' },
      }}
    >
      <Stack.Screen name="Home" component={HomeScreen} options={{ title: 'OrderMind' }} />

      <Stack.Screen name="ProductList" component={ProductListScreen} options={{ title: 'Products' }} />
      <Stack.Screen name="ProductForm" component={ProductFormScreen} options={{ title: 'Product' }} />
      <Stack.Screen name="Stock" component={StockScreen} options={{ title: 'Stock' }} />
      <Stack.Screen name="Movements" component={MovementsScreen} options={{ title: 'Stock history' }} />
      <Stack.Screen name="LowStock" component={LowStockScreen} options={{ title: 'Low stock' }} />

      <Stack.Screen name="CustomerList" component={CustomerListScreen} options={{ title: 'Customers' }} />
      <Stack.Screen name="CustomerDetail" component={CustomerDetailScreen} options={{ title: 'Customer' }} />
      <Stack.Screen name="CustomerForm" component={CustomerFormScreen} options={{ title: 'Customer' }} />
    </Stack.Navigator>
  );
}
