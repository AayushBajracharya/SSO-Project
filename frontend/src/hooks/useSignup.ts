import { useState } from 'react';
import { SubmitHandler } from 'react-hook-form';
import { User } from '../types/model';
import { signupAsync } from '../store/slices/authSlice';
import { useAppDispatch } from './useAppDispatch';
import { useAppSelector } from './useAppSelector';

type SignupData = Omit<User, 'userId'>;

export function useSignup(onClose: () => void) {
  const dispatch = useAppDispatch();
  const { loading, error } = useAppSelector((state) => state.auth);
  const [success, setSuccess] = useState(false);

  const handleSubmit: SubmitHandler<SignupData> = async (data) => {
    try {
      // userId: 0 removed — AuthServer assigns the ID on register
      await dispatch(signupAsync({ ...data, userId: 0 })).unwrap();
      setSuccess(true);
      onClose();
    } catch {
      // error handled in slice
    }
  };

  return { loading, error, success, handleSubmit };
}