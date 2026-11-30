import { lazy, Suspense } from 'react'
import { createBrowserRouter, RouterProvider } from 'react-router-dom'
import { PublicLayout } from './components/Layout'
import { LoadingState } from './components/States'
import HomePage from './pages/HomePage'
import { DestinationDetailPage, DestinationsPage } from './pages/DestinationPages'
import {
  AboutPage, ArticlePage, ContactPage, ContentPageView, FaqPage, JournalPage, NotFoundPage, PlanTripPage, ReviewsPage, TravelInfoPage,
} from './pages/InfoPages'
import { TourDetailPage, ToursPage } from './pages/TourPages'

// Admin code is split into separate chunks so public visitors never download it.
const AdminLayout = lazy(() => import('./admin/AdminLayout').then((m) => ({ default: m.AdminLayout })))
const LoginPage = lazy(() => import('./admin/AuthPages').then((m) => ({ default: m.LoginPage })))
const ResetPasswordPage = lazy(() => import('./admin/AuthPages').then((m) => ({ default: m.ResetPasswordPage })))
const AccountPage = lazy(() => import('./admin/AuthPages').then((m) => ({ default: m.AccountPage })))
const DashboardPage = lazy(() => import('./admin/EnquiryPages').then((m) => ({ default: m.DashboardPage })))
const EnquiriesPage = lazy(() => import('./admin/EnquiryPages').then((m) => ({ default: m.EnquiriesPage })))
const EnquiryDetailPage = lazy(() => import('./admin/EnquiryPages').then((m) => ({ default: m.EnquiryDetailPage })))
const ResourceListPage = lazy(() => import('./admin/ResourcePages').then((m) => ({ default: m.ResourceListPage })))
const ResourceEditPage = lazy(() => import('./admin/ResourcePages').then((m) => ({ default: m.ResourceEditPage })))
const SettingsPage = lazy(() => import('./admin/SettingsPages').then((m) => ({ default: m.SettingsPage })))
const CategoriesPage = lazy(() => import('./admin/SettingsPages').then((m) => ({ default: m.CategoriesPage })))

const s = (el: React.ReactNode) => <Suspense fallback={<LoadingState />}>{el}</Suspense>
const resourceKeys = ['destinations', 'tours', 'blog', 'faqs', 'testimonials', 'gallery', 'pages']

const router = createBrowserRouter([
  {
    element: <PublicLayout />,
    children: [
      { path: '/', element: <HomePage /> },
      { path: '/about', element: <AboutPage /> },
      { path: '/destinations', element: <DestinationsPage /> },
      { path: '/destinations/:slug', element: <DestinationDetailPage /> },
      { path: '/tours', element: <ToursPage /> },
      { path: '/tours/:slug', element: <TourDetailPage /> },
      { path: '/plan-your-trip', element: <PlanTripPage /> },
      { path: '/journal', element: <JournalPage /> },
      { path: '/reviews', element: <ReviewsPage /> },
      { path: '/travel-info', element: <TravelInfoPage /> },
      { path: '/travel-info/:slug', element: <ArticlePage /> },
      { path: '/contact', element: <ContactPage /> },
      { path: '/faq', element: <FaqPage /> },
      { path: '/privacy', element: <ContentPageView slug="privacy" /> },
      { path: '/terms', element: <ContentPageView slug="terms" /> },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
  { path: '/admin/login', element: s(<LoginPage />) },
  { path: '/admin/reset-password', element: s(<ResetPasswordPage />) },
  {
    path: '/admin',
    element: s(<AdminLayout />),
    children: [
      { index: true, element: s(<DashboardPage />) },
      { path: 'enquiries', element: s(<EnquiriesPage />) },
      { path: 'enquiries/:id', element: s(<EnquiryDetailPage />) },
      { path: 'categories', element: s(<CategoriesPage />) },
      { path: 'settings', element: s(<SettingsPage />) },
      { path: 'account', element: s(<AccountPage />) },
      ...resourceKeys.flatMap((k) => [
        { path: k, element: s(<ResourceListPage key={k} resourceKey={k} />) },
        { path: `${k}/:id`, element: s(<ResourceEditPage key={k} resourceKey={k} />) },
      ]),
    ],
  },
])

export default function App() {
  return <RouterProvider router={router} />
}
