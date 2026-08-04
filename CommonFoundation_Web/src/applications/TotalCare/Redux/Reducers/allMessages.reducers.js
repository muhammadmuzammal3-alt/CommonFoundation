import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, allMessagesConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const { COMPONENT_NAME, MESSAGES_ALL_COMMENTS } = allMessagesConstants;
const { CREATE, RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  messagesAllComments: [],
  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const allMessages = (state = initialState, action) => {
  switch (action.type) {
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, action.data);
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
      return updateObject(state, { items: [] });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
      return updateObject(state, { allItemsForExport: action.data.items });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
      return updateObject(state, { allItemsForExport: [] });
    case `${COMPONENT_NAME}_${CREATE}${globalConstants.SUCCESS}`:
      const newData = [...state.items];
      newData.push(action.data);
      return updateObject(state, { items: newData, total: state.total + 1 });
    case MESSAGES_ALL_COMMENTS:
      return updateObject(state, {
        messagesAllComments: action.data,
      });

    default:
      return state;
  }
};
