-- DEMO CONTENT for the Vintage database (generated with pg_dump from the API seeder).
-- Sample destinations, itineraries, articles and draft policy pages - replace with Navneet's verified content before launch.
-- Does NOT include users/passwords: the first admin is created by the API from user-secrets (SeedAdmin:*).
-- Run AFTER 01_schema.sql on an empty database.
--
-- PostgreSQL database dump
--

\restrict usIXd4aWIQ7NPyDQ57vNO0INWHFdjOKpn8vI8dPPGEU2FE22MXa450fpN8zLHTH

-- Dumped from database version 18.6
-- Dumped by pg_dump version 18.6

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Data for Name: blog_categories; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.blog_categories (id, name, slug, description, created_at, updated_at) VALUES (1, 'Culture & Etiquette', 'culture-etiquette', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.blog_categories (id, name, slug, description, created_at, updated_at) VALUES (2, 'Packing', 'packing', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.blog_categories (id, name, slug, description, created_at, updated_at) VALUES (3, 'Seasons', 'seasons', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.blog_categories (id, name, slug, description, created_at, updated_at) VALUES (4, 'Responsible Travel', 'responsible-travel', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.blog_categories (id, name, slug, description, created_at, updated_at) VALUES (5, 'Permits & Transport', 'permits-transport', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');


--
-- Data for Name: blog_posts; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.blog_posts (id, title, slug, excerpt, content, cover_image_url, cover_image_alt, meta_description, author_name, category_id, status, published_at, created_at, updated_at) VALUES (1, 'Temple etiquette: a short guide for first-time visitors', 'temple-etiquette-guide', 'Simple courtesies that will help you feel at ease in temples, monasteries and gurdwaras across the region.', '[DEMO ARTICLE - review before launch]

## Before you enter
Remove your shoes where others have, and cover shoulders and knees. Some places ask visitors to cover their heads - scarves are often provided.

## Inside
- Walk clockwise around stupas and prayer wheels.
- Ask before taking photographs, especially of people at prayer.
- Do not point your feet towards shrines or touch religious objects without invitation.

## Above all
Follow the lead of local visitors, and when in doubt, simply ask. People are almost always glad to help.', NULL, NULL, NULL, 'Navneet Singh', 1, 'Published', '2026-11-18 23:24:25.828965+05:30', '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.blog_posts (id, title, slug, excerpt, content, cover_image_url, cover_image_alt, meta_description, author_name, category_id, status, published_at, created_at, updated_at) VALUES (2, 'Packing for the Himalaya: layers, not luggage', 'packing-for-the-himalaya', 'Mountain weather changes quickly. A small set of good layers will serve you better than a heavy suitcase.', '[DEMO ARTICLE - review before launch]

## The layering principle
A base layer, a warm mid-layer and a windproof, waterproof shell will cover most conditions.

## Essentials
- Comfortable, broken-in walking shoes
- Sun hat, sunglasses and high-SPF sunscreen
- A reusable water bottle
- A small first-aid kit and any personal medication

## At altitude
Nights can be very cold even in summer. Pack a warm hat and gloves, and talk to your doctor about altitude before you travel.', NULL, NULL, NULL, 'Navneet Singh', 2, 'Published', '2026-11-24 23:24:25.828965+05:30', '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.blog_posts (id, title, slug, excerpt, content, cover_image_url, cover_image_alt, meta_description, author_name, category_id, status, published_at, created_at, updated_at) VALUES (3, 'Travelling responsibly in mountain communities', 'travelling-responsibly-mountain-communities', 'Small choices - where you stay, what you buy, how you use water - make a real difference to the places we visit.', '[DEMO ARTICLE - review before launch]

## Stay local
Family-run guesthouses and homestays keep more of your spending in the community.

## Use less
Water and fuel are precious in high, dry regions. Refill bottles rather than buying plastic, and take your rubbish back with you.

## Be a good guest
Learn a few words of greeting, dress respectfully and ask before photographing people.', NULL, NULL, NULL, 'Navneet Singh', 4, 'Published', '2026-11-28 23:24:25.828965+05:30', '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');


--
-- Data for Name: content_pages; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.content_pages (id, slug, title, content, meta_description, needs_owner_review, created_at, updated_at) VALUES (1, 'about', 'About Navneet', '## A personal welcome
Namaste, and welcome. I''m Navneet Singh. I plan and guide journeys for travellers from around the world who want to experience the Indian subcontinent and the Himalaya with someone who knows the roads, the seasons and the people.

[Owner to complete: your personal story - where you grew up, how you started guiding, and what you love most about sharing these places.]

## How I travel with you
- Every itinerary is planned personally, around your pace, interests and comfort.
- Small groups and private journeys, so there is time for real conversations and unplanned moments.
- Respect for local communities, sacred places and the environment.
- Honest advice about seasons, distances, altitude and what to expect.

## Why travel with confidence
You will be in contact with me directly from your first message to the end of your trip. I will help you understand practical matters such as visas, permits and travel conditions - though these are set by the authorities, can change, and must always be verified before each journey.

[Owner to confirm: languages spoken, years of guiding experience, and any licences or registrations. These are shown only once confirmed.]', 'Meet Navneet Singh, a personal travel host guiding international travellers through India, Nepal, Bhutan and Ladakh.', true, '2026-11-30 23:24:25.536112+05:30', '2026-11-30 23:24:25.536112+05:30');
INSERT INTO public.content_pages (id, slug, title, content, meta_description, needs_owner_review, created_at, updated_at) VALUES (2, 'privacy', 'Privacy Policy', '[DRAFT - to be reviewed by the business owner and, where appropriate, a legal adviser before launch.]

## What we collect
When you send an enquiry we collect the details you provide: your name, email address, country, optional phone or WhatsApp number, travel preferences and your message.

## How we use it
We use these details only to reply to your enquiry and to plan your trip if you choose to travel with us. We do not sell your information.

## How long we keep it
[Owner to define the retention period.]

## Your choices
You can ask us to see, correct or delete your information at any time by contacting us.

## Cookies and analytics
This website does not use advertising cookies. If privacy-friendly analytics are added in future, this page will be updated first.', 'How enquiry information is collected, used and protected.', true, '2026-11-30 23:24:25.536112+05:30', '2026-11-30 23:24:25.536112+05:30');
INSERT INTO public.content_pages (id, slug, title, content, meta_description, needs_owner_review, created_at, updated_at) VALUES (3, 'terms', 'Terms & Enquiry Conditions', '[DRAFT - to be reviewed by the business owner before launch.]

## Enquiries are not bookings
Sending an enquiry through this website does not create a booking, reservation or contract, and no payment is taken online. A trip is confirmed only when both parties agree a written itinerary and terms.

## Prices
Any prices shown are indicative. Final prices depend on dates, group size, accommodation and availability, and are confirmed in writing.

## Travel conditions
Border rules, visas, permits, transport and local conditions can change at short notice and must be verified before each trip. We cannot guarantee visa or permit approval, weather, wildlife sightings or specific outcomes.

## Cancellation
[Owner to provide the cancellation and refund policy.]

## Travel insurance
Comprehensive travel insurance is strongly recommended for all travellers, especially for trips at high altitude.', 'Terms of use, enquiry and cancellation information.', true, '2026-11-30 23:24:25.536112+05:30', '2026-11-30 23:24:25.536112+05:30');


--
-- Data for Name: destinations; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.destinations (id, name, slug, country, region, tagline, summary, overview, best_time_to_visit, highlights, culture, suggested_duration, travel_notes, needs_verification, verification_notes, hero_image_url, hero_image_alt, is_featured, sort_order, status, created_at, updated_at) VALUES (1, 'India', 'india', 'India', 'Rajasthan, the Golden Triangle and beyond', 'Forts, bazaars and living traditions', 'From the Mughal monuments of Agra to the desert forts of Rajasthan, India rewards slow, curious travel with remarkable history, food and hospitality.', 'India is vast and varied. A first journey often begins with the Golden Triangle - Delhi, Agra and Jaipur - and continues into Rajasthan''s palace cities and desert towns.

We travel at an unhurried pace, balancing famous monuments with markets, home-cooked meals and quieter corners.', 'For most of north India, October to March is generally the most comfortable period. April to June can be very hot, and the monsoon usually arrives between late June and September.', '{"Sunrise at the Taj Mahal","Old Delhi''s lanes and food","The forts and palaces of Jaipur and Jodhpur","Village life in rural Rajasthan"}', 'India''s cultures, languages and faiths vary from region to region. Dress modestly at religious sites, remove shoes where requested, and ask before photographing people.', '10 - 16 days', 'Most visitors need a visa arranged in advance. Requirements differ by nationality and change from time to time - please check official sources.', true, 'Seasons, permits and entry rules are general guidance only - verify before publishing and before each trip.', NULL, NULL, true, 1, 'Published', '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');
INSERT INTO public.destinations (id, name, slug, country, region, tagline, summary, overview, best_time_to_visit, highlights, culture, suggested_duration, travel_notes, needs_verification, verification_notes, hero_image_url, hero_image_alt, is_featured, sort_order, status, created_at, updated_at) VALUES (2, 'Nepal', 'nepal', 'Nepal', 'Kathmandu Valley, Pokhara and the Himalaya', 'Temples, trails and Himalayan views', 'Medieval squares, prayer flags and some of the world''s highest mountains - Nepal combines rich culture with gentle hikes and classic treks.', 'The Kathmandu Valley holds an extraordinary concentration of temples and historic squares. Beyond it, Pokhara and the foothills offer lake views and walks among terraced villages.', 'October to November and March to May are generally the most popular periods for clear views and trekking. Conditions vary by region and altitude.', '{"Durbar squares of the Kathmandu Valley","Boudhanath and Swayambhunath stupas","Sunrise over the Annapurna range","Foothill village walks"}', 'Hindu and Buddhist traditions are interwoven. Walk clockwise around stupas and ask before entering temples.', '8 - 14 days', 'Some trekking areas require permits. Rules change - verify current requirements before travel.', true, 'Seasons, permits and entry rules are general guidance only - verify before publishing and before each trip.', NULL, NULL, true, 2, 'Published', '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');
INSERT INTO public.destinations (id, name, slug, country, region, tagline, summary, overview, best_time_to_visit, highlights, culture, suggested_duration, travel_notes, needs_verification, verification_notes, hero_image_url, hero_image_alt, is_featured, sort_order, status, created_at, updated_at) VALUES (3, 'Bhutan', 'bhutan', 'Bhutan', 'Paro, Thimphu and Punakha', 'The quiet Himalayan kingdom', 'Fortress-monasteries, forested valleys and a deep respect for tradition make Bhutan one of the most distinctive places in the Himalaya.', 'Bhutan welcomes visitors with a focus on sustainable, high-value tourism. Journeys typically include Paro, Thimphu and the Punakha valley.', 'Spring (March to May) and autumn (September to November) are generally favoured for clearer skies and festivals.', '{"The hike to Paro Taktsang (Tiger''s Nest)","Punakha Dzong","Traditional festivals (tshechu)","Valley walks and farmhouse visits"}', 'Dress respectfully when visiting dzongs and temples - covered shoulders and long sleeves are expected.', '6 - 10 days', 'Bhutan applies a daily Sustainable Development Fee for most visitors and has specific entry procedures. Check current rules before planning.', true, 'Seasons, permits and entry rules are general guidance only - verify before publishing and before each trip.', NULL, NULL, true, 3, 'Published', '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');
INSERT INTO public.destinations (id, name, slug, country, region, tagline, summary, overview, best_time_to_visit, highlights, culture, suggested_duration, travel_notes, needs_verification, verification_notes, hero_image_url, hero_image_alt, is_featured, sort_order, status, created_at, updated_at) VALUES (4, 'Ladakh', 'ladakh', 'India', 'Leh, Nubra Valley and Pangong', 'High desert and ancient monasteries', 'A high-altitude land of monasteries, mountain passes and wide skies, Ladakh is one of the most striking landscapes in the Himalaya.', 'Leh is the gateway to Ladakh. Journeys usually begin with rest days to acclimatise before visiting monasteries, the Nubra Valley and high lakes.', 'Generally June to September, when roads and passes are usually open. Winter travel is possible but specialised.', '{"Thiksey and Hemis monasteries","Nubra Valley sand dunes","Pangong Tso","Village homestays"}', 'Ladakh is predominantly Buddhist with Muslim communities too. Turn prayer wheels clockwise and ask before photographing monks.', '8 - 12 days', 'Leh is at roughly 3,500 m. Allow time to acclimatise and consult your doctor about altitude. Some areas require permits - verify current rules.', true, 'Seasons, permits and entry rules are general guidance only - verify before publishing and before each trip.', NULL, NULL, true, 4, 'Published', '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');


--
-- Data for Name: faqs; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.faqs (id, question, answer, topic, destination_id, is_published, sort_order, created_at, updated_at) VALUES (1, 'Is sending an enquiry the same as booking?', 'No. An enquiry simply starts a conversation. Nothing is booked and no payment is taken until we have agreed a written itinerary and terms together.', 'Planning', NULL, true, 1, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.faqs (id, question, answer, topic, destination_id, is_published, sort_order, created_at, updated_at) VALUES (2, 'Can you create a completely custom trip?', 'Yes. Most journeys are tailored to each traveller''s interests, pace and dates. The itineraries on this site are starting points.', 'Planning', NULL, true, 2, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.faqs (id, question, answer, topic, destination_id, is_published, sort_order, created_at, updated_at) VALUES (3, 'Will you arrange my visa or permits?', 'We can advise on what is usually required and help with permits where they are arranged locally. Visas and permits are issued by the authorities, rules can change, and approval cannot be guaranteed - please always verify current requirements.', 'Practical', NULL, true, 1, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.faqs (id, question, answer, topic, destination_id, is_published, sort_order, created_at, updated_at) VALUES (4, 'Do I need travel insurance?', 'Comprehensive travel insurance is strongly recommended, and is essential for trips at high altitude. Please check that your policy covers the activities and altitudes on your itinerary.', 'Practical', NULL, true, 2, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.faqs (id, question, answer, topic, destination_id, is_published, sort_order, created_at, updated_at) VALUES (5, 'What about altitude in Ladakh?', 'Leh sits at roughly 3,500 m. Itineraries build in rest days to acclimatise. Please speak to your doctor before travelling to high altitude.', 'Practical', 4, true, 3, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');


--
-- Data for Name: tour_categories; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.tour_categories (id, name, slug, description, sort_order, created_at, updated_at) VALUES (1, 'Private', 'private', 'Private journeys', 0, '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');
INSERT INTO public.tour_categories (id, name, slug, description, sort_order, created_at, updated_at) VALUES (2, 'Custom', 'custom', 'Custom journeys', 1, '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');
INSERT INTO public.tour_categories (id, name, slug, description, sort_order, created_at, updated_at) VALUES (3, 'Cultural', 'cultural', 'Cultural journeys', 2, '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');
INSERT INTO public.tour_categories (id, name, slug, description, sort_order, created_at, updated_at) VALUES (4, 'Nature', 'nature', 'Nature journeys', 3, '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');
INSERT INTO public.tour_categories (id, name, slug, description, sort_order, created_at, updated_at) VALUES (5, 'Wildlife', 'wildlife', 'Wildlife journeys', 4, '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');
INSERT INTO public.tour_categories (id, name, slug, description, sort_order, created_at, updated_at) VALUES (6, 'Heritage', 'heritage', 'Heritage journeys', 5, '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');
INSERT INTO public.tour_categories (id, name, slug, description, sort_order, created_at, updated_at) VALUES (7, 'Spiritual', 'spiritual', 'Spiritual journeys', 6, '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');
INSERT INTO public.tour_categories (id, name, slug, description, sort_order, created_at, updated_at) VALUES (8, 'Adventure', 'adventure', 'Adventure journeys', 7, '2026-11-30 23:24:25.630344+05:30', '2026-11-30 23:24:25.630344+05:30');


--
-- Data for Name: tours; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.tours (id, title, slug, summary, description, duration_days, route, highlights, included, excluded, accommodation_notes, activity_level, price_from, price_currency, price_note, availability, hero_image_url, hero_image_alt, is_featured, sort_order, status, destination_id, category_id, created_at, updated_at) VALUES (1, 'Golden Triangle & Rajasthan Heritage', 'golden-triangle-rajasthan-heritage', 'A classic first journey through India''s great monuments and Rajasthan''s palace cities, at an unhurried pace.', 'DEMO CONTENT - sample itinerary for layout and testing. Replace with Navneet''s real itinerary before launch.

A classic first journey through India''s great monuments and Rajasthan''s palace cities, at an unhurried pace.', 12, 'Delhi - Agra - Jaipur - Jodhpur - Udaipur', '{"Taj Mahal at sunrise","Amber Fort","Mehrangarh Fort","Lake Pichola at dusk"}', '{"Personal guiding by Navneet","Private ground transport","Accommodation as agreed in your itinerary","Daily breakfast"}', '{"International flights","Visas and permits fees","Travel insurance","Personal expenses and tips"}', 'Characterful heritage hotels and comfortable guesthouses, chosen to suit your preferences - confirmed when planning.', 'Easy', NULL, NULL, 'Price on request - depends on dates, group size and accommodation.', 'OnRequest', NULL, NULL, true, 0, 'Published', 1, 6, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tours (id, title, slug, summary, description, duration_days, route, highlights, included, excluded, accommodation_notes, activity_level, price_from, price_currency, price_note, availability, hero_image_url, hero_image_alt, is_featured, sort_order, status, destination_id, category_id, created_at, updated_at) VALUES (2, 'Kathmandu Valley & Annapurna Foothills', 'kathmandu-valley-annapurna-foothills', 'Temples and old royal cities, followed by gentle foothill walks with Himalayan views.', 'DEMO CONTENT - sample itinerary for layout and testing. Replace with Navneet''s real itinerary before launch.

Temples and old royal cities, followed by gentle foothill walks with Himalayan views.', 9, 'Kathmandu - Bhaktapur - Pokhara - Dhampus', '{"Bhaktapur Durbar Square","Boudhanath Stupa","Phewa Lake","Village walk to Dhampus"}', '{"Personal guiding by Navneet","Private ground transport","Accommodation as agreed in your itinerary","Daily breakfast"}', '{"International flights","Visas and permits fees","Travel insurance","Personal expenses and tips"}', 'Characterful heritage hotels and comfortable guesthouses, chosen to suit your preferences - confirmed when planning.', 'Moderate', NULL, NULL, 'Price on request - depends on dates, group size and accommodation.', 'OnRequest', NULL, NULL, true, 0, 'Published', 2, 3, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tours (id, title, slug, summary, description, duration_days, route, highlights, included, excluded, accommodation_notes, activity_level, price_from, price_currency, price_note, availability, hero_image_url, hero_image_alt, is_featured, sort_order, status, destination_id, category_id, created_at, updated_at) VALUES (3, 'Bhutan: Dzongs & Valleys', 'bhutan-dzongs-and-valleys', 'A reflective journey through Bhutan''s fortress-monasteries, forested valleys and the hike to Tiger''s Nest.', 'DEMO CONTENT - sample itinerary for layout and testing. Replace with Navneet''s real itinerary before launch.

A reflective journey through Bhutan''s fortress-monasteries, forested valleys and the hike to Tiger''s Nest.', 7, 'Paro - Thimphu - Punakha - Paro', '{"Paro Taktsang hike","Punakha Dzong","Dochula Pass","Thimphu''s weekend market"}', '{"Personal guiding by Navneet","Private ground transport","Accommodation as agreed in your itinerary","Daily breakfast"}', '{"International flights","Visas and permits fees","Travel insurance","Personal expenses and tips"}', 'Characterful heritage hotels and comfortable guesthouses, chosen to suit your preferences - confirmed when planning.', 'Moderate', NULL, NULL, 'Price on request - depends on dates, group size and accommodation.', 'OnRequest', NULL, NULL, true, 0, 'Published', 3, 7, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tours (id, title, slug, summary, description, duration_days, route, highlights, included, excluded, accommodation_notes, activity_level, price_from, price_currency, price_note, availability, hero_image_url, hero_image_alt, is_featured, sort_order, status, destination_id, category_id, created_at, updated_at) VALUES (4, 'Ladakh: Monasteries & High Passes', 'ladakh-monasteries-high-passes', 'High-desert landscapes, centuries-old monasteries and mountain lakes, with time to acclimatise built in.', 'DEMO CONTENT - sample itinerary for layout and testing. Replace with Navneet''s real itinerary before launch.

High-desert landscapes, centuries-old monasteries and mountain lakes, with time to acclimatise built in.', 10, 'Leh - Nubra Valley - Pangong Tso - Leh', '{"Thiksey Monastery at dawn","Nubra Valley","Pangong Tso","Village homestay"}', '{"Personal guiding by Navneet","Private ground transport","Accommodation as agreed in your itinerary","Daily breakfast"}', '{"International flights","Visas and permits fees","Travel insurance","Personal expenses and tips"}', 'Characterful heritage hotels and comfortable guesthouses, chosen to suit your preferences - confirmed when planning.', 'Challenging', NULL, NULL, 'Price on request - depends on dates, group size and accommodation.', 'OnRequest', NULL, NULL, true, 0, 'Published', 4, 8, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');


--
-- Data for Name: gallery_items; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- Data for Name: site_settings; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (1, 'BusinessName', 'Navneet Singh Journeys', 'Business / brand name', 'Brand', true, 1, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (2, 'Tagline', 'Personally guided journeys across India, Nepal, Bhutan and Ladakh', 'Tagline', 'Brand', true, 2, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (3, 'HeroHeadline', 'Journeys written in the margins of old maps', 'Home hero headline', 'Home', true, 1, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (4, 'HeroSubheadline', 'Travel the Himalaya and the Indian subcontinent with Navneet Singh - a local guide who plans every route personally and travels it with you.', 'Home hero sub-headline', 'Home', true, 2, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (5, 'SiteNotice', 'Preview site: destinations, itineraries and articles shown are sample content and will be confirmed by Navneet before launch.', 'Site-wide notice banner (leave empty to hide)', 'Home', true, 3, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (6, 'BusinessEmail', NULL, 'Business email (owner to provide)', 'Contact', true, 1, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (7, 'BusinessPhone', NULL, 'Phone number incl. country code (owner to provide)', 'Contact', true, 2, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (8, 'WhatsAppNumber', NULL, 'WhatsApp number, digits only incl. country code (owner to provide)', 'Contact', true, 3, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (9, 'BusinessAddress', NULL, 'Public business address (optional - leave empty to hide)', 'Contact', true, 4, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (10, 'ResponseTime', 'Navneet aims to reply to every enquiry personally.', 'Response-time note shown on forms', 'Contact', true, 5, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (11, 'InstagramUrl', NULL, 'Instagram URL', 'Social', true, 1, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (12, 'FacebookUrl', NULL, 'Facebook URL', 'Social', true, 2, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (13, 'YouTubeUrl', NULL, 'YouTube URL', 'Social', true, 3, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (14, 'TripAdvisorUrl', NULL, 'TripAdvisor URL', 'Social', true, 4, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (15, 'LanguagesSpoken', NULL, 'Languages Navneet speaks (owner to confirm, comma-separated)', 'About', true, 1, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (16, 'GuidingExperience', NULL, 'Verified guiding experience statement (owner to provide)', 'About', true, 2, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');
INSERT INTO public.site_settings (id, key, value, label, "group", is_public, sort_order, created_at, updated_at) VALUES (17, 'Licences', NULL, 'Guide licences / registrations (owner to provide - shown only if filled)', 'About', true, 3, '2026-11-30 23:24:25.488095+05:30', '2026-11-30 23:24:25.488095+05:30');


--
-- Data for Name: testimonials; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.testimonials (id, guest_name, guest_country, trip_name, travel_date, content, rating, is_verified, is_published, sort_order, created_at, updated_at) VALUES (1, 'EXAMPLE - replace with a real guest', '-', 'Example only', NULL, 'This is a placeholder showing how a guest review appears in the admin area. Delete it and add genuine reviews only.', NULL, false, false, 0, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');


--
-- Data for Name: tour_itinerary_days; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (1, 1, 1, 'Arrive in Delhi', 'Welcome meeting and an easy first evening.', 'Delhi', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (2, 1, 2, 'Old & New Delhi', 'Old Delhi lanes, Jama Masjid and Humayun''s Tomb.', 'Delhi', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (3, 1, 3, 'To Agra', 'Drive to Agra; afternoon at Agra Fort.', 'Agra', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (4, 1, 4, 'Taj Mahal & on to Jaipur', 'Sunrise at the Taj Mahal, then drive to Jaipur via Fatehpur Sikri.', 'Jaipur', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (5, 2, 1, 'Arrive in Kathmandu', 'Welcome and a gentle walk around Thamel.', 'Kathmandu', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (6, 2, 2, 'Kathmandu''s sacred sites', 'Swayambhunath, Pashupatinath and Boudhanath.', 'Kathmandu', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (7, 2, 3, 'Bhaktapur', 'A day in the best-preserved of the valley''s royal cities.', 'Bhaktapur', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (8, 3, 1, 'Arrive in Paro', 'Scenic flight and transfer; visit Paro Rinpung Dzong.', 'Paro', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (9, 3, 2, 'To Thimphu', 'Explore the capital''s monuments and crafts.', 'Thimphu', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (10, 4, 1, 'Arrive in Leh', 'Rest and acclimatise - a deliberately quiet day.', 'Leh', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (11, 4, 2, 'Leh at an easy pace', 'Short walks to Leh Palace and Shanti Stupa.', 'Leh', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');
INSERT INTO public.tour_itinerary_days (id, tour_id, day_number, title, description, overnight, meals, created_at, updated_at) VALUES (12, 4, 3, 'Indus Valley monasteries', 'Thiksey, Hemis and Shey.', 'Leh', NULL, '2026-11-30 23:24:25.872416+05:30', '2026-11-30 23:24:25.872416+05:30');


--
-- Name: blog_categories_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.blog_categories_id_seq', 5, true);


--
-- Name: blog_posts_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.blog_posts_id_seq', 3, true);


--
-- Name: content_pages_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.content_pages_id_seq', 3, true);


--
-- Name: destinations_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.destinations_id_seq', 6, true);


--
-- Name: faqs_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.faqs_id_seq', 5, true);


--
-- Name: gallery_items_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.gallery_items_id_seq', 1, false);


--
-- Name: site_settings_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.site_settings_id_seq', 17, true);


--
-- Name: testimonials_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.testimonials_id_seq', 1, true);


--
-- Name: tour_categories_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.tour_categories_id_seq', 8, true);


--
-- Name: tour_itinerary_days_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.tour_itinerary_days_id_seq', 18, true);


--
-- Name: tours_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.tours_id_seq', 6, true);


--
-- PostgreSQL database dump complete
--

\unrestrict usIXd4aWIQ7NPyDQ57vNO0INWHFdjOKpn8vI8dPPGEU2FE22MXa450fpN8zLHTH

