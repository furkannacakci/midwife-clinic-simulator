using System.Collections.Generic;
using UnityEngine;

namespace MidwifeClinic.Clinical
{
    public sealed class ClinicRoomRegistry : MonoBehaviour
    {
        [SerializeField] private List<ClinicRoom> rooms = new();
        [SerializeField] private List<Transform> waitingAreaPoints = new();
        [SerializeField] private Transform paymentPoint;
        [SerializeField] private Transform exitPoint;
        private readonly Dictionary<RoomType, int> roomSlotCounters = new();
        private readonly Dictionary<RoomType, List<Patient>> roomOccupants = new();
        private readonly Dictionary<RoomType, Queue<Patient>> roomQueues = new();
        private int waitingAreaCounter;

        public Transform PaymentPoint => paymentPoint;
        public Transform ExitPoint => exitPoint;

        public void ApplyRoomLevel(int roomLevel)
        {
            int capacity = 1 + Mathf.Clamp(roomLevel, 0, 3);
            foreach (ClinicRoom room in rooms)
            {
                room?.SetCapacity(capacity);
            }

            foreach (ClinicRoom room in rooms)
            {
                if (room != null)
                {
                    DispatchNextWaitingPatient(room.RoomType);
                }
            }
        }

        public ClinicRoom Find(RoomType type)
        {
            foreach (ClinicRoom room in rooms)
            {
                if (room != null && room.RoomType == type)
                {
                    return room;
                }
            }

            return null;
        }

        public bool TrySendPatient(Patient patient, RoomType targetRoom)
        {
            ClinicRoom room = Find(targetRoom);
            if (patient == null || room == null)
            {
                return false;
            }

            if (TryOccupyRoom(room, patient))
            {
                SendPatientIntoRoom(patient, room);
                return true;
            }

            Queue<Patient> queue = GetQueue(targetRoom);
            if (!queue.Contains(patient))
            {
                queue.Enqueue(patient);
            }

            Transform waitingSpot = GetWaitingAreaPoint();
            patient.SendToWaitingArea(waitingSpot, BuildCorridorPath(patient.transform.position, waitingSpot.position));
            return true;
        }

        public void ReleaseRoom(RoomType roomType, Patient patient)
        {
            if (roomOccupants.TryGetValue(roomType, out List<Patient> occupants))
            {
                occupants.RemoveAll(active => active == null || active == patient || active.IsResolved);
            }

            DispatchNextWaitingPatient(roomType);
        }

        private bool TryOccupyRoom(ClinicRoom room, Patient patient)
        {
            List<Patient> occupants = GetOccupants(room.RoomType);
            occupants.RemoveAll(active => active == null || active.IsResolved);
            if (occupants.Count >= room.Capacity)
            {
                return false;
            }

            if (!occupants.Contains(patient))
            {
                occupants.Add(patient);
            }

            return true;
        }

        private void DispatchNextWaitingPatient(RoomType roomType)
        {
            ClinicRoom room = Find(roomType);
            if (room == null)
            {
                return;
            }

            Queue<Patient> queue = GetQueue(roomType);
            while (queue.Count > 0)
            {
                Patient patient = queue.Dequeue();
                if (patient == null || patient.IsResolved)
                {
                    continue;
                }

                if (TryOccupyRoom(room, patient))
                {
                    SendPatientIntoRoom(patient, room);
                    return;
                }

                queue.Enqueue(patient);
                return;
            }
        }

        private void SendPatientIntoRoom(Patient patient, ClinicRoom room)
        {
            Transform slot = CreateRoomSlot(room);
            patient.SendToRoom(slot, BuildCorridorPath(patient.transform.position, slot.position));
        }

        private List<Patient> GetOccupants(RoomType roomType)
        {
            if (!roomOccupants.TryGetValue(roomType, out List<Patient> occupants))
            {
                occupants = new List<Patient>();
                roomOccupants[roomType] = occupants;
            }

            return occupants;
        }

        private Queue<Patient> GetQueue(RoomType roomType)
        {
            if (!roomQueues.TryGetValue(roomType, out Queue<Patient> queue))
            {
                queue = new Queue<Patient>();
                roomQueues[roomType] = queue;
            }

            return queue;
        }

        private Transform GetWaitingAreaPoint()
        {
            if (waitingAreaPoints != null && waitingAreaPoints.Count > 0)
            {
                Transform point = waitingAreaPoints[waitingAreaCounter % waitingAreaPoints.Count];
                waitingAreaCounter++;
                return point;
            }

            GameObject fallback = new GameObject("Waiting Area Fallback");
            fallback.transform.position = new Vector3(-3.5f, 0f, -5.6f);
            return fallback.transform;
        }

        private Transform CreateRoomSlot(ClinicRoom room)
        {
            int counter = roomSlotCounters.TryGetValue(room.RoomType, out int value) ? value : 0;
            roomSlotCounters[room.RoomType] = counter + 1;

            Vector3[] offsets =
            {
                new Vector3(-0.65f, 0f, 0.85f),
                new Vector3(0.15f, 0f, 1.05f),
                new Vector3(-1.2f, 0f, 0.65f),
                new Vector3(0.95f, 0f, 0.65f),
                new Vector3(-0.25f, 0f, 1.65f)
            };

            GameObject slot = new GameObject($"{room.RoomType} Patient Slot {counter + 1}");
            slot.transform.position = room.WaitingPoint.position + offsets[counter % offsets.Length];
            return slot.transform;
        }

        private static IReadOnlyList<Vector3> BuildCorridorPath(Vector3 from, Vector3 to)
        {
            List<Vector3> path = new List<Vector3>();
            Vector3 lobbyFront = new Vector3(-4.8f, 0f, -10.8f);
            Vector3 deskBypass = new Vector3(-4.8f, 0f, -2.4f);
            Vector3 central = new Vector3(0f, 0f, 4.8f);
            Vector3 roomApproach = GetRoomApproach(to);

            AddIfUseful(path, from, lobbyFront);
            AddIfUseful(path, from, deskBypass);
            AddIfUseful(path, from, central);
            AddIfUseful(path, from, new Vector3(roomApproach.x, 0f, central.z));
            AddIfUseful(path, from, roomApproach);
            return path;
        }

        public IReadOnlyList<Vector3> BuildPathToPayment(Vector3 from)
        {
            return BuildCorridorPath(from, paymentPoint != null ? paymentPoint.position : new Vector3(-2.2f, 0f, 1f));
        }

        private static Vector3 GetRoomApproach(Vector3 to)
        {
            if (to.z < -7f)
            {
                return new Vector3(to.x, 0f, -8.45f);
            }

            if (to.z > 5.5f)
            {
                return new Vector3(to.x, 0f, 6.25f);
            }

            if (to.x > 9.5f)
            {
                return new Vector3(10.7f, 0f, to.z);
            }

            if (to.x < -9.5f)
            {
                return new Vector3(-10.7f, 0f, to.z);
            }

            return new Vector3(to.x, 0f, to.z - 1.7f);
        }

        private static void AddIfUseful(List<Vector3> path, Vector3 from, Vector3 point)
        {
            if (path.Count > 0 && Vector3.Distance(path[path.Count - 1], point) < 0.4f)
            {
                return;
            }

            if (Vector3.Distance(from, point) > 0.6f)
            {
                path.Add(point);
            }
        }
    }
}
