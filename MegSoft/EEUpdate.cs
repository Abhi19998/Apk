namespace MegSoft;

public class EEUpdate
{
	public byte[] EEBuffer;

	public string EEType;

	public int EELength;

	public int EEChecksum;

	public bool EECheckSuccess;

	public int EECheckFailPageNum;

	public EEUpdate(byte[] EEBuffer, int EELength)
	{
		this.EEBuffer = new byte[EELength];
		EEBuffer.CopyTo(this.EEBuffer, 0);
		EEChecksum = GetCheckSum(this.EEBuffer, 0, EELength);
		SetEEType(EELength);
	}

	public void SetEEType(int EELength)
	{
		this.EELength = EELength;
		switch (EELength)
		{
		case 256:
			EEType = "24C02";
			EECheckSuccess = VerificationCheckSum(1);
			break;
		case 512:
			EEType = "24C04";
			EECheckSuccess = VerificationCheckSum(2);
			break;
		case 768:
			EEType = "24C08";
			EECheckSuccess = VerificationCheckSum(3);
			break;
		case 1280:
		case 2048:
			EEType = "24C16";
			EECheckSuccess = VerificationCheckSum(5);
			break;
		default:
			EEType = "None,";
			EECheckSuccess = false;
			break;
		}
	}

	private bool VerificationCheckSum(int pagenum)
	{
		for (int i = 0; i < pagenum; i++)
		{
			if ((byte)GetCheckSum(EEBuffer, i * 256, 255) != EEBuffer[255 + i * 256])
			{
				EECheckFailPageNum = i + 1;
				return false;
			}
		}
		return true;
	}

	private int GetCheckSum(byte[] buf, int offset, int length)
	{
		int num = 0;
		for (int i = 0; i < length; i++)
		{
			num += buf[i + offset];
		}
		return num;
	}
}
